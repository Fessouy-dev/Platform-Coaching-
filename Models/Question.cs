namespace Plateform_Coaching.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; } // Le texte de la question
        public ICollection<UserAnswer> UserAnswers { get; set; } = new List<UserAnswer>(); // Liste des réponses de l'utilisateur
    }
}
