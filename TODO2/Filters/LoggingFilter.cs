using Microsoft.AspNetCore.Mvc.Filters;
using System.IO;
using System;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace TODO2.Filters
{
    public class LoggingFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string logFilePath = "Logs/actions.txt";
            string logDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");

            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            string actionName = context.RouteData.Values["action"].ToString();
            string controllerName = context.RouteData.Values["controller"].ToString();
            string username = context.HttpContext.Session.GetString("Login") ?? "Anonyme";

            string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - Utilisateur: {username} - Contrôleur: {controllerName} - Action: {actionName}";

            File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
        }
    }
}