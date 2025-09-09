using Microsoft.AspNetCore.Mvc;
using Serenity.Web;

namespace MovieTutorial.Administration.Pages;

[PageAuthorize(typeof(TenantRow))]
public class TenantPage : Controller
{
    [Route("Administration/Tenant")]
    public ActionResult Index()
    {
        return this.GridPage<TenantRow>("@/Administration/Tenant/TenantPage");
    }
}