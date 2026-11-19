using BlazorRecipeDesign.Model;
using Microsoft.EntityFrameworkCore;

namespace BlazorRecipeDesign.Data
{
    public class RecipeDbContext : DbContext
    {
        public RecipeDbContext(DbContextOptions<RecipeDbContext> options) : base(options)
        {
        }

        public DbSet<Recipe> Recipes => Set<Recipe>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Recipe>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Name).IsRequired().HasMaxLength(200);
                entity.Property(r => r.Description).HasMaxLength(2000);
                entity.Property(r => r.Category).HasConversion<string>().HasMaxLength(50);
                entity.Property(r => r.RecipeImgPath).HasMaxLength(260);
                entity.Ignore(r => r.RecipeImg);
            });
        }
    }
}
