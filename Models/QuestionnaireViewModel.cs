namespace Plateform_Coaching.Models
{
    public class QuestionnaireViewModel
    {
        public int ClientId { get; set; }
        public int Age { get; set; }
        public decimal Taille { get; set; }
        public bool ExerciceRegulier { get; set; }
        public bool Fitness { get; set; }
        public bool PratiqueChezSoi { get; set; }
        public string Sexe { get; set; }

        // Liste des questions de type QuestionViewModel
        public List<QuestionViewModel> Questions { get; set; } = new List<QuestionViewModel>();
    }
}
