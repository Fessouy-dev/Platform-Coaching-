using Azure;

namespace Plateform_Coaching.Models
{
    public class Questionnaire
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public Client? Client { get; set; } // Facultatif si nécessaire

        public int? Age { get; set; } // Vérifiez si cela doit rester un entier
        public decimal? Taille { get; set; } // Utilisez decimal si nécessaire
        public bool? ExerciceRegulier { get; set; }
        public bool? Fitness { get; set; }
        public bool? PratiqueChezSoi { get; set; }

        public string Sexe { get; set; }

    }
}

