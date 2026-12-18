using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Obscura.Web.Controllers;

internal sealed class HideDesignShowcaseConvention : IApplicationModelConvention
{
    public void Apply(ApplicationModel application)
    {
        var showcase = application.Controllers.SingleOrDefault(
            controller => controller.ControllerType.AsType() == typeof(DesignShowcaseController));
        if (showcase is not null)
        {
            application.Controllers.Remove(showcase);
        }
    }
}
