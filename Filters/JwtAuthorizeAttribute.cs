using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace MedicalApp.Filters
{
    public class JwtAuthorizeAttribute : AuthorizeAttribute
    {
        private readonly string[] _allowedRoles;

        public JwtAuthorizeAttribute(params string[] roles)
        {
            _allowedRoles = roles;
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            var token = httpContext.Request.Cookies["jwt_token"]?.Value;
            if (string.IsNullOrEmpty(token)) return false;

            var jwtService = DependencyResolver.Current.GetService<Services.IJwtService>();
            var principal = jwtService.ValidateToken(token);
            if (principal == null) return false;

            var role = principal.FindFirst("role")?.Value;

            if (_allowedRoles != null && _allowedRoles.Length > 0 && !_allowedRoles.Contains(role))
                return false;

            httpContext.User = principal;
            return true;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
            {
                { "controller", "Account" },
                { "action", "Login" },
                { "area", "" }
            });
        }
    }
}
