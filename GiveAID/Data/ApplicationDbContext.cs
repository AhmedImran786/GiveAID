using GiveAID.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<NGO> NGOs { get; set; }
        public DbSet<Partner> Partners { get; set; }
        public DbSet<Cause> Causes { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<Programme> Programmes { get; set; }
        public DbSet<ProgrammeInterest> ProgrammeInterests { get; set; }
        public DbSet<GalleryItem> Gallery { get; set; }
        public DbSet<Query> Queries { get; set; }
        public DbSet<QueryReply> QueryReplies { get; set; }
        public DbSet<Invitation> Invitations { get; set; }
        public DbSet<AboutSection> AboutSections { get; set; }
        public DbSet<HelpCentreItem> HelpCentre { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Prevent duplicate programme participation requests by the same user
            builder.Entity<ProgrammeInterest>()
                .HasIndex(pi => new { pi.ProgrammeId, pi.UserId })
                .IsUnique();

            // Ensure unique transaction reference codes
            builder.Entity<Donation>()
                .HasIndex(d => d.TransactionReference)
                .IsUnique();

            // Ensure unique section keys for About Us CMS blocks
            builder.Entity<AboutSection>()
                .HasIndex(a => a.SectionKey)
                .IsUnique();

            // Configure safe delete behaviors to prevent SQL Server multiple cascade path errors
            builder.Entity<Donation>()
                .HasOne(d => d.User)
                .WithMany(u => u.Donations)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Donation>()
                .HasOne(d => d.Cause)
                .WithMany(c => c.Donations)
                .HasForeignKey(d => d.CauseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Donation>()
                .HasOne(d => d.NGO)
                .WithMany(n => n.Donations)
                .HasForeignKey(d => d.NGOId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Programme>()
                .HasOne(p => p.NGO)
                .WithMany(n => n.Programmes)
                .HasForeignKey(p => p.NGOId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ProgrammeInterest>()
                .HasOne(pi => pi.Programme)
                .WithMany(p => p.ProgrammeInterests)
                .HasForeignKey(pi => pi.ProgrammeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ProgrammeInterest>()
                .HasOne(pi => pi.User)
                .WithMany(u => u.ProgrammeInterests)
                .HasForeignKey(pi => pi.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Query>()
                .HasOne(q => q.User)
                .WithMany(u => u.Queries)
                .HasForeignKey(q => q.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<QueryReply>()
                .HasOne(qr => qr.Query)
                .WithMany(q => q.Replies)
                .HasForeignKey(qr => qr.QueryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<QueryReply>()
                .HasOne(qr => qr.RepliedByUser)
                .WithMany(u => u.QueryReplies)
                .HasForeignKey(qr => qr.RepliedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Invitation>()
                .HasOne(i => i.SenderUser)
                .WithMany(u => u.Invitations)
                .HasForeignKey(i => i.SenderUserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}