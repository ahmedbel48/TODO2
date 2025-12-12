using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.AspNetCore.Mvc;

namespace TODO2.Filters
{
    public class ThemeFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string theme = context.HttpContext.Request.Cookies["Theme"];

            if (string.IsNullOrEmpty(theme))
            {
                theme = "default";
                CookieOptions options = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(30),
                    IsEssential = true
                };
                context.HttpContext.Response.Cookies.Append("Theme", theme, options);
            }

            if (context.Controller is Controller controller)
            {
                controller.ViewData["Theme"] = theme;
            }
        }
    }
}