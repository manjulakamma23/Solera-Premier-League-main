//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Design;

//namespace Solera_Premier_League.Data
//{
//    public class SPLDbContextFactory : IDesignTimeDbContextFactory<SPLDbContext>
//    {
//        public SPLDbContext CreateDbContext(string[] args)
//        {
//            var optionsBuilder = new DbContextOptionsBuilder<SPLDbContext>();

//            // ✅ IMPORTANT: Use your actual SQL Server connection string here
//            optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=SPLDB;Integrated Security=True");

//            return new SPLDbContext(optionsBuilder.Options);
//        }
//    }
//}
