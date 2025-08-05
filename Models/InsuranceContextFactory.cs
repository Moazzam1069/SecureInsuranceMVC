using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace InsuranceMVC.Models
{
    // This tells dotnet-ef how to create the context at design-time for migrations
    public class InsuranceContextFactory : IDesignTimeDbContextFactory<InsuranceContext>
    {
        public InsuranceContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<InsuranceContext>();
            optionsBuilder.UseSqlite("Data Source=InsuranceMVC.db");

            return new InsuranceContext(optionsBuilder.Options);
        }
    }
}
