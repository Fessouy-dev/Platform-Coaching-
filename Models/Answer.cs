namespace Plateform_Coaching.Models
{
    public class UserAnswer
    {
        public int Id { get; set; }
        public int UserId { get; set; } // Référence à l'utilisateur (Client)
        public int QuestionId { get; set; } // Référence à la question
        public string Answer { get; set; } // Réponse de l'utilisateur
    }
}