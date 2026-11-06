using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;

namespace Api.Tests.Authorization;

public class ControllerAuthorizationTests
{
    private static readonly HashSet<Type> AnonymousByDesignControllers =
    [
        // Verified by a Svix signature instead of a JWT.
        typeof(Api.Controllers.ClerkWebhookController),
    ];

    public static TheoryData<Type> Controllers
    {
        get
        {
            var data = new TheoryData<Type>();
            foreach (var type in typeof(Program).Assembly.GetTypes()
                         .Where(t => !t.IsAbstract && typeof(ControllerBase).IsAssignableFrom(t))
                         .OrderBy(t => t.Name))
            {
                if (!AnonymousByDesignControllers.Contains(type))
                {
                    data.Add(type);
                }
            }

            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Controllers))]
    public void Every_controller_or_action_requires_authorization_or_explicit_anonymous(Type controller)
    {
        var controllerHasAuthorize = controller
            .GetCustomAttributes<AuthorizeAttribute>(inherit: true)
            .Any();

        var controllerHasAllowAnonymous = controller
            .GetCustomAttributes<AllowAnonymousAttribute>(inherit: true)
            .Any();

        // If the whole controller is explicitly Authorized or explicitly AllowAnonymous, it passes
        if (controllerHasAuthorize || controllerHasAllowAnonymous)
        {
            return;
        }

        var actions = controller
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.GetCustomAttributes<HttpMethodAttribute>(inherit: true).Any())
            .ToList();

        actions.Should().NotBeEmpty($"{controller.Name} should expose at least one HTTP action");

        var unprotected = actions
            .Where(a => !a.GetCustomAttributes<AllowAnonymousAttribute>(inherit: true).Any())
            .Where(a => !a.GetCustomAttributes<AuthorizeAttribute>(inherit: true).Any())
            .Select(a => a.Name)
            .ToList();

        unprotected.Should().BeEmpty(
            $"{controller.Name} has actions without explicit [Authorize] or [AllowAnonymous], and lacks class-level attributes: {string.Join(", ", unprotected)}");
    }
}
