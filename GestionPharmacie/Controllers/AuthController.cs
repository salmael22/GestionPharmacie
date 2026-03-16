using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace GestionPharmacie.Controllers
{
    public class AuthController : Controller
    {
        // Identifiants codés en dur
        private const string USERNAME = "pharmacie";
        private const string PASSWORD = "1234";

        // GET: Auth/Login
        public IActionResult Login()
        {
            // Si déjà connecté, rediriger vers Home
            if (HttpContext.Session.GetString("IsLoggedIn") == "true")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // POST: Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            if (username == USERNAME && password == PASSWORD)
            {
                // Créer la session
                HttpContext.Session.SetString("IsLoggedIn", "true");
                HttpContext.Session.SetString("Username", username);

                TempData["SuccessMessage"] = "✅ Connexion réussie ! Bienvenue.";
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.ErrorMessage = "❌ Nom d'utilisateur ou mot de passe incorrect";
                return View();
            }
        }

        // GET: Auth/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["InfoMessage"] = "👋 Vous avez été déconnecté avec succès";
            return RedirectToAction("Login");
        }
    }
}