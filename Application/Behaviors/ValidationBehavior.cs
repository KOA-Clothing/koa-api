using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
        where TResponse : class
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (!_validators.Any())
                return await next();

            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            var failures = validationResults.SelectMany(r => r.Errors).Where(f => f != null).ToList();

            if (failures.Count == 0)
                return await next();

            // Build error message
            var errorMessages = failures.Select(f => f.ErrorMessage).ToList();
            var combinedError = string.Join(" | ", errorMessages);

            // Create a failure Result<T> – we need to cast because TResponse is generic
            // Since TResponse is Result<T> for our commands, we can construct it.
            // But we need to know the type T (the success data type).
            // We can use reflection or assume TResponse is Result<something>.
            // Safer: Use a helper method.

            return CreateFailureResult<TResponse>(combinedError, ErrorCodes.ValidationFailed);
        }

        private static TResponse CreateFailureResult<TResponse>(string error, string errorCode) where TResponse : class
        {
            // We assume TResponse is Result<T> for some T. We can't construct it generically without knowing T.
            // We'll use reflection to invoke the static Failure method.
            var resultType = typeof(Result<>).MakeGenericType(typeof(TResponse).GetGenericArguments()[0]);
            var failureMethod = resultType.GetMethod("Failure", new[] { typeof(string), typeof(string) });
            if (failureMethod == null)
                throw new InvalidOperationException("Result<T> does not have a Failure method.");

            return (TResponse)failureMethod.Invoke(null, new object[] { error, errorCode })!;
        }
    }
}
