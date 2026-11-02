using FluentValidation;
using MediatR;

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

            return CreateFailureResult(combinedError, ErrorCodes.ValidationFailed);
        }

        private static TResponse CreateFailureResult(string error, string errorCode)
        {
            var resultType = typeof(Result<>).MakeGenericType(typeof(TResponse).GetGenericArguments()[0]);
            var failureMethod = resultType.GetMethod("Failure", new[] { typeof(string), typeof(string) });
            if (failureMethod == null)
                throw new InvalidOperationException("Result<T> does not have a Failure method.");

            return (TResponse)failureMethod.Invoke(null, new object[] { error, errorCode })!;
        }
    }
}
