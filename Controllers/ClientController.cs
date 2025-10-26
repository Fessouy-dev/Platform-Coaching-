using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Plateform_Coaching.DATA;
using Plateform_Coaching.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;
using Newtonsoft.Json;

namespace Plateform_Coaching.Controllers
{
    public class ClientController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var clients = _context.Clients
                         .Select(c => new
                         {
                             Client = c,
                             Questionnaire = _context.Questionnaires.FirstOrDefault(q => q.ClientId == c.Id)
                         })
                         .ToList();

            return View(clients);
        }

        // Action pour afficher le formulaire de connexion
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string motDePasse)
        {
            var client = _context.Clients.FirstOrDefault(c => c.Email == email && c.MotDePasse == motDePasse);

            if (client != null)
            {
                HttpContext.Session.SetInt32("ClientId", client.Id);

                var questionnaireExistant = _context.Questionnaires.Any(q => q.ClientId == client.Id);
                if (questionnaireExistant)
                {
                    return RedirectToAction("Questionnaire", "Client");
                }

                return RedirectToAction("Questionnaire","Client");
            }
            else
            {
                TempData["Error"] = "Aucun compte trouvé avec cet email.";
                return RedirectToAction("Sinscrire");
            }
        }

        public IActionResult Sinscrire()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Sinscrire(Client client)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorDetails"] = string.Join(" | ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));

                TempData["Error"] = "Veuillez remplir correctement tous les champs.";
                return View(client);
            }

            _context.Clients.Add(client);
            _context.SaveChanges();

            TempData["Message"] = "Votre compte a été créé avec succès !";
           
            return RedirectToAction("Login");
        }

        // Action pour afficher le formulaire du questionnaire (ajoutée)
        [HttpGet]
        public ActionResult Questionnaire()
        {
            var clientId = HttpContext.Session.GetInt32("ClientId");
            if (clientId == null)
            {
                return RedirectToAction("Login");
            }

            // Récupérer les questions depuis la base de données
            var questions = _context.Questions.ToList();

            // Préparer le modèle pour afficher le questionnaire
            var questionnaireViewModel = new QuestionnaireViewModel
            {
                ClientId = clientId.Value,
                Questions = questions.Select(q => new QuestionViewModel
                {
                    Id = q.Id,
                    Text = q.Text,
                    UserAnswer = string.Empty  // Initialisation des réponses de l'utilisateur
                }).ToList()
            };
            ViewData["HideHeader"] = true;

            return RedirectToAction("Forfait", "Coach");
        }


        // Action POST pour soumettre le questionnaire
        [HttpPost]
        public IActionResult Questionnaire(QuestionnaireViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Veuillez remplir correctement tous les champs.";
                return View(model);
            }

            var clientId = HttpContext.Session.GetInt32("ClientId");
            if (clientId == null)
            {
                TempData["Error"] = "Client non connecté. Veuillez vous connecter.";
                return RedirectToAction("Login");
            }

            // Vérifier si un questionnaire existe déjà pour le client
            var questionnaire = _context.Questionnaires.FirstOrDefault(q => q.ClientId == clientId.Value);

            if (questionnaire == null)
            {
                // Créer un nouveau questionnaire
                questionnaire = new Questionnaire
                {
                    ClientId = clientId.Value,
                    Age = model.Age,
                    Taille = model.Taille,
                    ExerciceRegulier = model.ExerciceRegulier,
                    Fitness = model.Fitness,
                    PratiqueChezSoi = model.PratiqueChezSoi,
                    Sexe = model.Sexe
                };
                _context.Questionnaires.Add(questionnaire);
            }
            else
            {
                // Mettre à jour le questionnaire existant
                questionnaire.Age = model.Age;
                questionnaire.Taille = model.Taille;
                questionnaire.ExerciceRegulier = model.ExerciceRegulier;
                questionnaire.Fitness = model.Fitness;
                questionnaire.PratiqueChezSoi = model.PratiqueChezSoi;
                questionnaire.Sexe = model.Sexe;
            }

            // Enregistrer les modifications dans la base de données
            _context.SaveChanges();

            TempData["Message"] = "Votre questionnaire a été soumis avec succès.";
            ViewData["HideHeader"] = true;
            return RedirectToAction("Forfait","Coach");
        }


        // Action pour afficher le questionnaire du client
        public IActionResult AfficherQuestionnaire()
        {
            var clientId = HttpContext.Session.GetInt32("ClientId");
            if (clientId == null)
            {
                return RedirectToAction("Login");
            }

            var questionnaire = _context.Questionnaires.FirstOrDefault(q => q.ClientId == clientId.Value);

            if (questionnaire == null)
            {
                return RedirectToAction("Questionnaire");
            }

            // Récupérer les réponses du questionnaire depuis la session
            var answersJson = HttpContext.Session.GetString("QuestionnaireAnswers");
            if (!string.IsNullOrEmpty(answersJson))
            {
                var model = JsonConvert.DeserializeObject<QuestionnaireViewModel>(answersJson);
                return View(model);
            }

            return View(questionnaire); // Si les réponses ne sont pas en session, on affiche celles de la base de données
        }

        // Action POST pour modifier le questionnaire
        [HttpPost]
        public IActionResult ModifierQuestionnaire(QuestionnaireViewModel model)
        {
            if (ModelState.IsValid)
            {
                var clientId = HttpContext.Session.GetInt32("ClientId");
                if (clientId == null)
                {
                    TempData["Error"] = "Client non connecté. Veuillez vous connecter.";
                    return RedirectToAction("Login");
                }

                var questionnaire = _context.Questionnaires.FirstOrDefault(q => q.ClientId == clientId.Value);
                if (questionnaire == null)
                {
                    questionnaire = new Questionnaire
                    {
                        ClientId = clientId.Value
                    };
                    _context.Questionnaires.Add(questionnaire);
                }

                // Mise à jour des données du questionnaire
                questionnaire.Age = model.Age;
                questionnaire.Taille = model.Taille;
                questionnaire.ExerciceRegulier = model.ExerciceRegulier;
                questionnaire.Fitness = model.Fitness;
                questionnaire.PratiqueChezSoi = model.PratiqueChezSoi;

                _context.SaveChanges();

                TempData["Message"] = "Questionnaire mis à jour avec succès.";
                return RedirectToAction("AfficherQuestionnaire");
            }

            return View(model);
        }

        // Action pour déconnecter l'utilisateur
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // Action pour afficher le tableau de bord du client

        public IActionResult DaShobord()
        {
            return View();
        }


    }
}
