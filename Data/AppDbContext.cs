using AzureYachts.Models;
using Microsoft.EntityFrameworkCore;

namespace AzureYachts.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Yacht> Yachts { get; set; }

        // Добавляем таблицу для картинок
        public DbSet<YachtImage> YachtImages { get; set; }
    }
}