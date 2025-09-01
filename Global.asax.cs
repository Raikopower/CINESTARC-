using System.Web.Mvc;
using System.Web.Routing;

namespace swcinestar
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            swcinestar.App_Start.RouteConfig.RegisterRoutes(RouteTable.Routes);
        }
    }
}