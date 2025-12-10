using Microsoft.EntityFrameworkCore;
using Csharp_project.Models;

namespace Csharp_project.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Work> Works { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Rating> Ratings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка связей
            modelBuilder.Entity<Work>()
                .HasOne(w => w.Author)
                .WithMany(u => u.Works)
                .HasForeignKey(w => w.AuthorId)
                .OnDelete(DeleteBehavior.SetNull); // При удалении пользователя произведения остаются

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.SetNull); // При удалении пользователя комментарии остаются

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Work)
                .WithMany(w => w.Comments)
                .HasForeignKey(c => c.WorkId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Rating>()
                .HasOne(r => r.User)
                .WithMany(u => u.Ratings)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Rating>()
                .HasOne(r => r.Work)
                .WithMany(w => w.Ratings)
                .HasForeignKey(r => r.WorkId)
                .OnDelete(DeleteBehavior.Cascade);

            // Уникальный индекс для предотвращения множественных оценок от одного пользователя
            modelBuilder.Entity<Rating>()
                .HasIndex(r => new { r.UserId, r.WorkId })
                .IsUnique()
                .HasFilter("[UserId] IS NOT NULL");

            // Индексы для оптимизации поиска
            modelBuilder.Entity<Work>()
                .HasIndex(w => w.Title);

            modelBuilder.Entity<Work>()
                .HasIndex(w => w.Genre);

            modelBuilder.Entity<Work>()
                .HasIndex(w => w.AuthorId);
        }
    }
}

