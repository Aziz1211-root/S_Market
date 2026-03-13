using System;
using Microsoft.EntityFrameworkCore;

namespace S_market
{
    public class Context_Root : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Подключение к существующей базе данных
            string connectionString = "Data Source=D:\\roottoor\\DB\\RooT.db"; // Замените на путь к вашей базе данных
            //"Data Source=C:\\Path\\To\\Your\\Database.db";
            optionsBuilder.UseSqlite(connectionString);
        }
    }
}
