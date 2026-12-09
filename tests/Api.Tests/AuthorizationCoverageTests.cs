
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;

public class AuthorizationCoverageTests
{
    [Fact]
    public void Every_action_requires_authorization_or_is_explicitly_anonymous()
    {
        var controllers = typeof(Program).Assembly.GetTypes()
            .Where(t => typeof(ControllerBase).IsAssignableFrom(t) && !t.IsAbstract);

        var missing = new List<string>();

        foreach (var controller in controllers)
        {
            var controllerAuthorized = controller.GetCustomAttribute<AuthorizeAttribute>() != null;
            var controllerAnonymous = controller.GetCustomAttribute<AllowAnonymousAttribute>() != null;

            var actions = controller
                .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any());

            foreach (var action in actions)
            {
                var authorized = controllerAuthorized || action.GetCustomAttribute<AuthorizeAttribute>() != null;
                var anonymous = controllerAnonymous || action.GetCustomAttribute<AllowAnonymousAttribute>() != null;

                if (!authorized && !anonymous)
                    missing.Add(controller.Name + "." + action.Name);
            }
        }

        Assert.True(missing.Count == 0,
            "Endpoints with no [Authorize] and no [AllowAnonymous]: " + string.Join(", ", missing));
    }
}
