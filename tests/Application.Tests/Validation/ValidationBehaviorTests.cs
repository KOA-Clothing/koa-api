using Domain.Behaviors;
using FluentValidation;
using MediatR;

namespace Application.Tests.Validation;

public class ValidationBehaviorTests
{
    private sealed record TestRequest(string Name, int Age) : IRequest<Result<string>>;

    private sealed class NameValidator : AbstractValidator<TestRequest>
    {
        public NameValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
        }
    }

    private sealed class AgeValidator : AbstractValidator<TestRequest>
    {
        public AgeValidator()
        {
            RuleFor(x => x.Age).GreaterThanOrEqualTo(18).WithMessage("Must be an adult.");
        }
    }

    private static async Task<Result<string>> Next()
    {
        await Task.Yield();
        return Result<string>.Success("handler-ran");
    }

    [Fact]
    public async Task No_validators_short_circuits_to_the_handler()
    {
        var behavior = new ValidationBehavior<TestRequest, Result<string>>([]);

        var result = await behavior.Handle(new TestRequest("", 1), _ => Next(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data.Should().Be("handler-ran");
    }

    [Fact]
    public async Task Valid_request_short_circuits_to_the_handler()
    {
        var behavior = new ValidationBehavior<TestRequest, Result<string>>([new NameValidator(), new AgeValidator()]);

        var result = await behavior.Handle(new TestRequest("Ada", 30), _ => Next(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Data.Should().Be("handler-ran");
    }

    [Fact]
    public async Task Invalid_request_returns_validation_failure_and_does_not_call_the_handler()
    {
        var handlerRan = false;
        var behavior = new ValidationBehavior<TestRequest, Result<string>>([new NameValidator()]);

        var result = await behavior.Handle(
            new TestRequest("", 30),
            _ =>
            {
                handlerRan = true;
                return Next();
            },
            CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.ValidationFailed);
        result.Error.Should().Contain("Name is required.");
        handlerRan.Should().BeFalse();
    }

    [Fact]
    public async Task Failures_from_multiple_validators_are_combined()
    {
        var behavior = new ValidationBehavior<TestRequest, Result<string>>([new NameValidator(), new AgeValidator()]);

        var result = await behavior.Handle(new TestRequest("", 10), _ => Next(), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Name is required.");
        result.Error.Should().Contain("Must be an adult.");
    }
}
