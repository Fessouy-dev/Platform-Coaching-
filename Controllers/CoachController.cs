using Microsoft.AspNetCore.Mvc;
using Plateform_Coaching.DATA;
using Plateform_Coaching.Models;

namespace Plateform_Coaching.Controllers
{
    public class CoachController : Controller
    {

        private readonly ApplicationDbContext _context;

        public CoachController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Inscription()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Inscription(CoachAdmin coach)
        {
            if (ModelState.IsValid)
            {
                _context.CoachAdmins.Add(coach);
                _context.SaveChanges();
                return RedirectToAction("Confirmation"); // Rediriger vers une page de confirmation
            }

            return View(coach);
        }
        [HttpGet]
        public IActionResult login()
        {
            return View();      
        }


        public IActionResult login(string Email, string MotPasse)
        {
            var coach = _context.CoachAdmins.FirstOrDefault(c => c.Email == Email && c.MotDePasse == MotPasse);
            if (coach != null)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                TempData["ErreurMessage"] = "Email ou mot de passe incorrect";
                return RedirectToAction("login");
            }

        }

           
        
        [HttpGet]
        public IActionResult Forfait()
        {
            var packs = _context.Packs.ToList(); // Récupère tous les packs depuis la base
            return View(packs);
        }
        public IActionResult Paiement(int packId)
        {
            // Rechercher le pack dans la base de données
            var pack = _context.Packs.FirstOrDefault(p => p.Id == packId);

            if (pack == null)
            {
                return NotFound("Pack non trouvé.");
            }

            // Créer un modèle de paiement
            var paiement = new Paiement
            {
                Montant = pack.Prix, // Le montant correspond au prix du pack
                MethodePaiement = string.Empty, // Méthode à choisir plus tard
                DatePaiement = DateTime.Now, // Remplira après confirmation
            };

            // Ajouter l'Id du pack pour traçabilité
            ViewBag.PackId = packId;
            ViewData["HideHeader"] = true;

            return View(paiement);
        }



        
        [HttpPost]
        public IActionResult ConfirmerPaiement(Paiement paiement, string PayPalEmail, string NumeroCarte, string ExpirationCarte, string CvcCarte)
        {
            if (string.IsNullOrWhiteSpace(paiement.MethodePaiement))
            {
                ModelState.AddModelError("MethodePaiement", "Veuillez sélectionner une méthode de paiement.");
                return View("Paiement", paiement);
            }

            if (paiement.MethodePaiement == "PayPal")
            {
                if (string.IsNullOrWhiteSpace(PayPalEmail))
                {
                    ModelState.AddModelError("PayPalEmail", "Veuillez fournir un e-mail PayPal.");
                    return View("Paiement", paiement);
                }
            }
            else if (paiement.MethodePaiement == "Carte de crédit")
            {
                if (string.IsNullOrWhiteSpace(NumeroCarte) || string.IsNullOrWhiteSpace(ExpirationCarte) || string.IsNullOrWhiteSpace(CvcCarte))
                {
                    ModelState.AddModelError("Carte", "Veuillez fournir toutes les informations nécessaires pour la carte bancaire.");
                    return View("Paiement", paiement);
                }
            }

            // Si toutes les validations sont correctes, continuer
            paiement.DatePaiement = DateTime.Now;
            _context.Paiements.Add(paiement);
            _context.SaveChanges();

            return RedirectToAction("DaShobord", "Client", new { packId = paiement.PackId });
        }


    }
}
