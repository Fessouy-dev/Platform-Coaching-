
using Microsoft.EntityFrameworkCore;
using Plateform_Coaching.Models;
using Plateform_Coaching.Models;
using Plateform_Coaching.Models;
using Plateform_Coaching.Models;

namespace Plateform_Coaching.DATA
{
	public class ApplicationDbContext : DbContext
	{
		public DbSet<Client> Clients { get; set; }
		public DbSet<CoachAdmin> CoachAdmins { get; set; }
		public DbSet<Programme> Programmes { get; set; }
		public DbSet<Paiement> Paiements { get; set; }
		public DbSet<Pack> Packs { get; set; }
		public DbSet<ContenuEducatif> ContenusEducatifs { get; set; }
		public DbSet<Questionnaire> Questionnaires { get; set; }
		public DbSet<Question> Questions { get; set; }





        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
	   : base(options) { }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<CoachAdmin>()
			.HasKey(coach => coach.Id);
            modelBuilder.Entity<Questionnaire>()
          .HasOne(q => q.Client)
          .WithMany() // ou .HasOne(), selon votre logique
          .HasForeignKey(q => q.ClientId);
        }
	}

}
