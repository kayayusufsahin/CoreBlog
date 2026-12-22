using entity;
using entity.conti;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace dataacseslayer.concreat
{
    public class context : IdentityDbContext<userapp, apprpol, int>
    {
        // Bağlantı dizesi artık WebApplication1/appsettings.json içindeki "DefaultConnection" değerinden gelir.
        public context(DbContextOptions<context> options) : base(options)
        {
        }

        public DbSet<about> abouts { get; set; } = null!;
        public DbSet<blog> blogs { get; set; } = null!;
        public DbSet<comment> comments { get; set; } = null!;
        public DbSet<cotact> cotacts { get; set; } = null!;
        public DbSet<katagori> katagoris { get; set; } = null!;
        public DbSet<writer> writers { get; set; } = null!;
        public DbSet<Newsletter> Newsletter { get; set; } = null!;
        public DbSet<bildirimler> bildirimlers { get; set; } = null!;
        public DbSet<Message> Messages { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<blog>()
                .HasOne(b => b.katagorı)
                .WithMany(k => k.Blogs)
                .HasForeignKey(b => b.katagoriID);

            builder.Entity<blog>()
                .HasOne(b => b.writer)
                .WithMany(w => w.blogs)
                .HasForeignKey(b => b.yazarID);

            builder.Entity<comment>()
                .HasOne(c => c.blogs)
                .WithMany(b => b.comments)
                .HasForeignKey(c => c.blogID);

            // Sohbet: iki ayrı yazar ilişkisi -> çoklu cascade yolu olmaması için Restrict
            builder.Entity<Message>(m =>
            {
                m.HasOne(x => x.Sender)
                    .WithMany()
                    .HasForeignKey(x => x.SenderID)
                    .OnDelete(DeleteBehavior.Restrict);

                m.HasOne(x => x.Receiver)
                    .WithMany()
                    .HasForeignKey(x => x.ReceiverID)
                    .OnDelete(DeleteBehavior.Restrict);

                m.HasIndex(x => new { x.SenderID, x.ReceiverID });
                m.HasIndex(x => x.SentAt);
            });
        }
    }

    /// <summary>
    /// "dotnet ef migrations add ..." komutlarının tasarım zamanında context oluşturabilmesi için.
    /// </summary>
    public class contextDesignFactory : IDesignTimeDbContextFactory<context>
    {
        public context CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<context>()
                .UseSqlServer("server=.\\SQL2019;database=CoreBlogNet9Db;integrated security=true;TrustServerCertificate=True;")
                .Options;
            return new context(options);
        }
    }
}
