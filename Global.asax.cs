using System;
using System.Data.Entity;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using MedicalApp.App_Start;
using MedicalApp.Migrations;
using MedicalApp.Models;

namespace MedicalApp
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            try
            {
                // Set database initializer
                Database.SetInitializer(new MigrateDatabaseToLatestVersion<HospitalDbContext, Configuration>());

                AreaRegistration.RegisterAllAreas();
                UnityConfig.RegisterComponents();
                FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
                RouteConfig.RegisterRoutes(RouteTable.Routes);
                BundleConfig.RegisterBundles(BundleTable.Bundles);
            }
            catch (Exception ex)
            {
                // Log startup error
                var logger = NLog.LogManager.GetCurrentClassLogger();
                logger.Fatal(ex, "Application failed to start");
                throw; // Re-throw to see the actual error
            }
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            var exception = Server.GetLastError();
            var logger = NLog.LogManager.GetCurrentClassLogger();
            logger.Error(exception, "Unhandled application error");

            Response.Clear();
            Server.ClearError();

            var httpException = exception as HttpException;
            var httpCode = httpException?.GetHttpCode() ?? 500;

            Response.Redirect($"/Error/Index?code={httpCode}");
        }
    }
}
