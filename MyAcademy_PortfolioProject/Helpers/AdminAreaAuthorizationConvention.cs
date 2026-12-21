using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Authorization;

namespace MyAcademy_PortfolioProject.Helpers
{
    // [Area("Admin")] olan her controller'a otomatik olarak giriş şartı ekler.
    // Böylece ileride eklenen admin controller'ları da unutulmadan korunur.
    public class AdminAreaAuthorizationConvention : IControllerModelConvention
    {
        public void Apply(ControllerModel controller)
        {
            var area = controller.Attributes.OfType<AreaAttribute>().FirstOrDefault();
            if (area == null || !string.Equals(area.RouteValue, "Admin", StringComparison.OrdinalIgnoreCase))
                return;

            var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
            controller.Filters.Add(new AuthorizeFilter(policy));
        }
    }
}
