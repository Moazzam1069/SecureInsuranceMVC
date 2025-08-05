using Microsoft.EntityFrameworkCore;

namespace InsuranceMVC.Models
{
    public class InsuranceContext : DbContext
    {
        public InsuranceContext(DbContextOptions<InsuranceContext> options) : base(options)
        {
        }

        public DbSet<Insuree> Insurees { get; set; } = null!;
    }
}
