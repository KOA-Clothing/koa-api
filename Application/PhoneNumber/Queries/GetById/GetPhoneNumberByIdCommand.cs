using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Queries.GetById
{
    public class GetPhoneNumberByIdCommand : IRequest<Result<GetPhoneNumberByIdResponse>>
    {
        public Guid PhoneNumberId { get; set; }
    }
}
