using Domain.Behaviors;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;

namespace Application.Orders.Commands.PlaceOrder
{
    public class PlaceOrderHandler : IRequestHandler<PlaceOrderCommand, Result<OrderDto>>
    {
        private static readonly TimeSpan ReservationWindow = TimeSpan.FromMinutes(10);

        private readonly IUserContext _userContext;
        private readonly IUserRepository _userRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IOrderNumberGenerator _orderNumberGenerator;
        private readonly IUnitOfWork _unitOfWork;

        public PlaceOrderHandler(
            IUserContext userContext,
            IUserRepository userRepository,
            IOrderRepository orderRepository,
            IAddressRepository addressRepository,
            IInventoryRepository inventoryRepository,
            IOrderNumberGenerator orderNumberGenerator,
            IUnitOfWork unitOfWork)
        {
            _userContext = userContext;
            _userRepository = userRepository;
            _orderRepository = orderRepository;
            _addressRepository = addressRepository;
            _inventoryRepository = inventoryRepository;
            _orderNumberGenerator = orderNumberGenerator;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<OrderDto>> Handle(PlaceOrderCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (string.IsNullOrEmpty(clerkUserId))
            {
                return Result<OrderDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            // get user entity
            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId, ct);
            if (user == null)
            {
                return Result<OrderDto>.Failure("User profile not found.", ErrorCodes.NotFound);
            }

            // Validate Items Payload
            if (request.Items == null || !request.Items.Any())
            {
                return Result<OrderDto>.Failure("Order must contain at least one item.", ErrorCodes.BadRequest);
            }

            if (request.Items.Any(i => i.Quantity <= 0))
            {
                return Result<OrderDto>.Failure("Item quantity must be greater than zero.", ErrorCodes.BadRequest);
            }

            // Resolve Address Entity (Existing DB record or newly persisted record)
            var addressResult = await ResolveAddressAsync(user, request.DeliveryAddress, ct);
            if (!addressResult.IsSuccess)
            {
                return Result<OrderDto>.Failure(addressResult.Error!, addressResult.ErrorCode);
            }

            var address = addressResult.Data!;

            string deliveryAddressSnapshot =
                $"{address.HouseNo}, " +
                $"{address.AddressLine1}" +
                $"{(string.IsNullOrWhiteSpace(address.AddressLine2) ? "" : ", " + address.AddressLine2)}, " +
                $"{address.City}, {address.Province}, " +
                $"{address.Zipcode}, {address.Country}";

            var requestedInventoryIds = request.Items.Select(i => i.InventoryId).Distinct().ToList();

            await _unitOfWork.BeginTransactionAsync(ct);

            try
            {
                // Fetch inventory and pricing inside the transaction. Stock is never
                // modified in memory: the conditional UPDATE below is the only writer.
                var inventories = await _inventoryRepository.GetByIdsWithVariantAndProductAsync(requestedInventoryIds, ct);

                if (inventories.Count != requestedInventoryIds.Count)
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    return Result<OrderDto>.Failure("One or more selected products are unavailable.", ErrorCodes.BadRequest);
                }

                var inventoryById = inventories.ToDictionary(i => i.Id);
                var orderItems = new List<OrderItem>();
                decimal subtotal = 0m;

                foreach (var itemRequest in request.Items)
                {
                    var inventory = inventoryById[itemRequest.InventoryId];
                    var variant = inventory.Variant;

                    // Price evaluation from DB (never trust frontend amounts)
                    decimal unitPrice = variant.Product.SellingPrice;
                    decimal discountPercentage = variant.Product.DiscountPercentage;

                    decimal itemDiscount = Math.Round(
                        unitPrice * (discountPercentage / 100m),
                        2,
                        MidpointRounding.AwayFromZero
                    );

                    decimal discountedUnitPrice = unitPrice - itemDiscount;
                    decimal totalPrice = discountedUnitPrice * itemRequest.Quantity;

                    subtotal += totalPrice;

                    var orderItem = new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        InventoryId = inventory.Id,
                        VariantId = variant.Id,
                        ProductId = variant.ProductId,
                        Sku = variant.Sku,
                        ProductName = variant.Product?.Name ?? "Unknown Product",
                        CategoryName = variant.Product?.Category?.Name ?? "Uncategorized",
                        Size = variant.Size,
                        ColorName = variant.Color.Name,
                        ColorHexCode = variant.Color.HexCode,
                        SwatchImageUrl = variant.Color.SwatchImageUrl,
                        Gender = variant.Product?.Gender ?? Gender.Unisex,
                        AgeGroup = variant.Product?.AgeGroup ?? AgeGroup.Adult,
                        Quantity = itemRequest.Quantity,
                        UnitPrice = unitPrice,
                        DiscountAmount = itemDiscount,
                        TotalPrice = totalPrice,
                        CreatedAt = DateTimeOffset.UtcNow,
                        PrimaryImageUrl =
                            variant.Product?.ProductImages?
                                .FirstOrDefault(i => i.IsPrimary && i.ColorId == variant.ColorId && i.DeletedAt == null)?.ImageUrl
                            ?? variant.Product?.ProductImages?
                                .FirstOrDefault(i => i.IsPrimary && i.ColorId == null && i.DeletedAt == null)?.ImageUrl
                            ?? variant.Product?.ProductImages?
                                .FirstOrDefault(i => i.ColorId == variant.ColorId && i.DeletedAt == null)?.ImageUrl
                            ?? variant.Product?.ProductImages?
                                .FirstOrDefault(i => i.ColorId == null && i.DeletedAt == null)?.ImageUrl,
                    };

                    orderItems.Add(orderItem);
                }

                // Reserve rows in a deterministic order so concurrent multi-item
                // orders cannot deadlock while locking inventory rows.
                foreach (var itemRequest in request.Items.OrderBy(i => i.InventoryId))
                {
                    var reserved = await _inventoryRepository.TryReserveStockAsync(
                        itemRequest.InventoryId,
                        itemRequest.Quantity,
                        ct);

                    if (!reserved)
                    {
                        await _unitOfWork.RollbackAsync(CancellationToken.None);
                        return Result<OrderDto>.Failure(
                            $"Insufficient stock for item '{inventoryById[itemRequest.InventoryId].Variant.Product?.Name ?? "Product"}'.",
                            ErrorCodes.Conflict);
                    }
                }

                // Calculate Order Totals
                decimal shippingFee = subtotal > 10000m ? 0m : 350m;
                decimal taxAmount = 0m;
                decimal totalDiscount = 0m;
                decimal totalAmount = subtotal + shippingFee + taxAmount - totalDiscount;

                var orderId = Guid.NewGuid();
                var orderNumber = _orderNumberGenerator.GenerateOrderNumber();

                var order = new Order
                {
                    Id = orderId,
                    OrderNumber = orderNumber,
                    UserId = user.Id,
                    AddressId = address.Id,
                    Status = OrderStatus.PENDING,
                    PaymentStatus = PaymentStatus.PENDING,
                    Subtotal = subtotal,
                    DiscountAmount = totalDiscount,
                    ShippingFee = shippingFee,
                    TaxAmount = taxAmount,
                    TotalAmount = totalAmount,
                    Notes = request.Notes,
                    DeliveryAddressString = deliveryAddressSnapshot,
                    ReservedUntil = DateTimeOffset.UtcNow.Add(ReservationWindow),
                    CreatedAt = DateTimeOffset.UtcNow,
                    OrderItems = orderItems
                };

                order.OrderStatusHistory.Add(new OrderStatusHistory
                {
                    Id = Guid.NewGuid(),
                    OrderId = orderId,
                    Status = OrderStatus.PENDING,
                    Notes = "Order placed by customer. Awaiting payment.",
                    CreatedBy = user.Id,
                    CreatedByClerkId = clerkUserId,
                    CreatedAt = DateTimeOffset.UtcNow
                });

                order.Payments.Add(new Payment
                {
                    Id = Guid.NewGuid(),
                    OrderId = orderId,
                    Amount = totalAmount,
                    Currency = "LKR",
                    Method = PaymentMethod.CARD,
                    Status = PaymentStatus.PENDING,
                    GatewayProvider = "payhere",
                    CreatedAt = DateTimeOffset.UtcNow
                });

                await _orderRepository.AddAsync(order, ct);
                await _unitOfWork.CommitAsync(ct);

                return Result<OrderDto>.Success(MapToDto(order, address));
            }
            catch
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

        private async Task<Result<Domain.Entities.Address>> ResolveAddressAsync(User user, DeliveryAddressDto dto, CancellationToken ct)
        {
            if (dto.Id.HasValue && dto.Id.Value != Guid.Empty)
            {
                var existingAddress = await _addressRepository.GetByIdAsync(dto.Id.Value, ct);
                if (existingAddress == null || existingAddress.UserId != user.Id)
                {
                    return Result<Domain.Entities.Address>.Failure("Selected shipping address is invalid.", ErrorCodes.BadRequest);
                }

                return Result<Domain.Entities.Address>.Success(existingAddress);
            }

            // Creating a new address record.
            var newAddress = new Domain.Entities.Address
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Type = AddressType.DELIVERY,
                IsDefault = false,
                Label = dto.Label!.Trim(),
                HouseNo = dto.HouseNo!.Trim(),
                AddressLine1 = dto.AddressLine1!.Trim(),
                AddressLine2 = string.IsNullOrWhiteSpace(dto.AddressLine2) ? null : dto.AddressLine2.Trim(),
                City = dto.City!.Trim(),
                Province = dto.Province!.Trim(),
                Zipcode = dto.Zipcode!.Trim(),
                Country = string.IsNullOrWhiteSpace(dto.Country) ? "Sri Lanka" : dto.Country.Trim(),
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            var savedAddress = await _addressRepository.AddAsync(newAddress, ct);
            if (savedAddress == null)
            {
                return Result<Domain.Entities.Address>.Failure("Failed to save the new shipping address.", ErrorCodes.InternalError);
            }
            return Result<Domain.Entities.Address>.Success(savedAddress);
        }

        private static OrderDto MapToDto(Order order, Domain.Entities.Address address)
        {
            return new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                UserId = order.UserId,
                Status = order.Status,
                PaymentStatus = order.PaymentStatus,
                Subtotal = order.Subtotal,
                DiscountAmount = order.DiscountAmount,
                ShippingFee = order.ShippingFee,
                TaxAmount = order.TaxAmount,
                TotalAmount = order.TotalAmount,
                Notes = order.Notes,
                CancelReason = order.CancelReason,
                CreatedAt = order.CreatedAt,
                DeliveryAddress = new AddressDto
                {
                    Id = address.Id,
                    Label = address.Label,
                    HouseNo = address.HouseNo,
                    AddressLine1 = address.AddressLine1,
                    AddressLine2 = address.AddressLine2,
                    City = address.City,
                    Province = address.Province,
                    Zipcode = address.Zipcode,
                    Country = address.Country
                },
                OrderItems = order.OrderItems.Select(item => new OrderItemDto
                {
                    Id = item.Id,
                    InventoryId = item.InventoryId ?? Guid.Empty,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    DiscountAmount = item.DiscountAmount,
                    TotalPrice = item.TotalPrice,
                    CreatedAt = item.CreatedAt
                }).ToList()
            };
        }
    }
}
