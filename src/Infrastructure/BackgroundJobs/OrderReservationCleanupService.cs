using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundJobs
{
    /// <summary>
    /// Cancels pending orders whose 10-minute payment reservation has elapsed
    /// and returns their reserved stock to the available pool.
    /// </summary>
    public sealed class OrderReservationCleanupService : BackgroundService
    {
        private const int BatchSize = 50;
        private static readonly TimeSpan CleanupInterval = TimeSpan.FromSeconds(30);
        private const string ExpiryReason = "Payment reservation window expired.";

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<OrderReservationCleanupService> _logger;

        public OrderReservationCleanupService(
            IServiceScopeFactory scopeFactory,
            ILogger<OrderReservationCleanupService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Catch up immediately on startup, then run on a fixed cadence.
            await RunOnceSafelyAsync(stoppingToken);

            using var timer = new PeriodicTimer(CleanupInterval);
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await RunOnceSafelyAsync(stoppingToken);
            }
        }

        /// <summary>
        /// Processes one batch of expired reservations. Public so integration
        /// tests can exercise the logic without waiting for the timer.
        /// </summary>
        public async Task CleanupExpiredReservationsAsync(CancellationToken ct = default)
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var orderRepository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();

            var expiredIds = await orderRepository.GetExpiredPendingReservationIdsAsync(
                DateTimeOffset.UtcNow,
                BatchSize,
                ct);

            foreach (var orderId in expiredIds)
            {
                await CancelExpiredOrderAsync(orderId, ct);
            }
        }

        private async Task CancelExpiredOrderAsync(Guid orderId, CancellationToken ct)
        {
            // Each order gets a fresh scope (and therefore a fresh DbContext and
            // transaction) so one bad row cannot poison the rest of the batch.
            await using var scope = _scopeFactory.CreateAsyncScope();
            var orderRepository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
            var inventoryRepository = scope.ServiceProvider.GetRequiredService<IInventoryRepository>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            await unitOfWork.BeginTransactionAsync(ct);

            try
            {
                await orderRepository.LockOrderAsync(orderId, ct);

                var order = await orderRepository.FindByIdWithDetailsAsync(orderId, ct);
                if (order == null || order.Status != OrderStatus.PENDING)
                {
                    // A webhook or a customer cancel won the race.
                    await unitOfWork.RollbackAsync(CancellationToken.None);
                    return;
                }

                order.Status = OrderStatus.CANCELLED;
                order.PaymentStatus = PaymentStatus.FAILED;
                order.CancelReason = ExpiryReason;
                order.ReservedUntil = null;

                foreach (var payment in order.Payments.Where(p => p.Status == PaymentStatus.PENDING))
                {
                    payment.Status = PaymentStatus.FAILED;
                    payment.FailureReason = ExpiryReason;
                    payment.UpdatedAt = DateTimeOffset.UtcNow;
                }

                await orderRepository.AddStatusHistoryAsync(new OrderStatusHistory
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    Status = OrderStatus.CANCELLED,
                    Notes = ExpiryReason + " Reserved stock released.",
                    CreatedBy = Guid.Empty,
                    CreatedByClerkId = null,
                    CreatedAt = DateTimeOffset.UtcNow
                }, ct);

                foreach (var item in order.OrderItems.Where(i => i.InventoryId.HasValue))
                {
                    await inventoryRepository.ReleaseReservedStockAsync(
                        item.InventoryId!.Value,
                        item.Quantity,
                        ct);
                }

                await orderRepository.UpdateAsync(order, ct);
                await unitOfWork.CommitAsync(ct);

                _logger.LogInformation("Cancelled expired reservation for order {OrderId}.", orderId);
            }
            catch
            {
                await unitOfWork.RollbackAsync(CancellationToken.None);
                throw;
            }
            finally
            {
                await unitOfWork.DisposeAsync();
            }
        }

        private async Task RunOnceSafelyAsync(CancellationToken ct)
        {
            try
            {
                await CleanupExpiredReservationsAsync(ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                // Shutdown in progress.
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to clean up expired order reservations.");
            }
        }
    }
}
