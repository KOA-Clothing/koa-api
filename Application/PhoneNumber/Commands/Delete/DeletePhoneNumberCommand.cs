using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PhoneNumber.Commands.Delete
{
    public class DeletePhoneNumberCommand : IRequest<Result<DeletePhoneNumberResponse>>
    {
        public Guid PhoneNumberId { get; set; }
    }
}
