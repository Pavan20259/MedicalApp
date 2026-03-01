using System.Web.Mvc;

namespace MedicalApp.Filters
{
    public class GlobalExceptionFilter : FilterAttribute, IExceptionFilter
    {
        public void OnException(ExceptionContext filterContext)
        {
            if (filterContext.ExceptionHandled)
                return;

            var logger = NLog.LogManager.GetCurrentClassLogger();
            var actionName = filterContext.RouteData?.Values["action"]?.ToString() ?? "Unknown";
            logger.Error(filterContext.Exception, "Unhandled exception in action {0}", actionName);

            filterContext.ExceptionHandled = true;
            filterContext.Result = new RedirectResult("/Error/Index");
        }
    }
}
