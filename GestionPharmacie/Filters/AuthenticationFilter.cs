using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GestionPharmacie.Filters
{
    public class AuthenticationFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Récupérer le contrôleur et l'action
            var controller = context.RouteData.Values["controller"]?.ToString();
            var action = context.RouteData.Values["action"]?.ToString();

            // Ne pas rediriger si on est déjà sur Auth/Login
            if (controller == "Auth" && action == "Login")
            {
                return;
            }

            // Vérifier si l'utilisateur est connecté
            var isLoggedIn = context.HttpContext.Session.GetString("IsLoggedIn");

            if (isLoggedIn != "true")
            {
                // Rediriger vers la page de login
                context.Result = new RedirectToActionResult("Login", "Auth", null);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Ne rien faire après l'exécution
        }
    }
}