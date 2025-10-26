namespace Plateform_Coaching.Models
{
    public class Pack
    {
        public int Id { get; set; }          
        public string Nom { get; set; }       
        public TypeDePack Type { get; set; }  
        public float Prix { get; set; }      
    }

    public enum TypeDePack
    {
        Standard,  
        Premium,   
        VIP        
    }
}
