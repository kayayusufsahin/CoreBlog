using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BlogApidemo.dataAccsesslayer
{
    public class context : DbContext
    {
        public context(DbContextOptions<context> options) : base(options) { }

        public DbSet<çalışan> çalışans { get; set; } = null!;
    }

    public class contextDesignFactory : IDesignTimeDbContextFactory<context>
    {
        public context CreateDbContext(string[] args) =>
            new(new DbContextOptionsBuilder<context>()
                .UseSqlServer("server=.\\SQL2019;database=CoreBlogApıDb;integrated security=true;TrustServerCertificate=True;")
                .Options);
    }
}
