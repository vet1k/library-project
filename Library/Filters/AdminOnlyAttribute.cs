using System.Web;
using System.Web.Mvc;

namespace Library.Filters
{
    // Власний фільтр авторизації — дозволяє доступ тільки адміністратору
    public class AdminOnlyAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            // Спочатку перевіряємо чи користувач залогінений
            if (!httpContext.Request.IsAuthenticated)
                return false;

            // Потім перевіряємо чи він адмін
            return httpContext.Session["Role"]?.ToString() == "Admin";
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            // Якщо не адмін — перенаправляємо на сторінку "Доступ заборонено"
            filterContext.Result = new RedirectResult("~/Account/AccessDenied");
        }
    }
}