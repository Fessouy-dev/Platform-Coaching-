namespace Plateform_Coaching.Models
{
	public class Client
	{
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string MotDePasse { get; set; }
        public string Objectif { get; set; }

        public ICollection<Questionnaire> Questionnaires { get; set; } = new List<Questionnaire>(); // Initialiser la collection


    }
}
