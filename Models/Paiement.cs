namespace Plateform_Coaching.Models
{
    public class Paiement
    {
        public int Id { get; set; } // ID unique pour chaque paiement
        public float Montant { get; set; } // Montant payé
        public DateTime DatePaiement { get; set; } // Date du paiement
        public string MethodePaiement { get; set; } // Ex: Carte de crédit, PayPal, etc.
        public int PackId { get; set; } // L'ID du Pack acheté
        public Pack? Pack { get; set; } // Navigation vers le Pack associé
    }

}