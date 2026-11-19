using BlazorRecipeDesign.Data;
using BlazorRecipeDesign.Model;
using Microsoft.EntityFrameworkCore;

namespace BlazorRecipeDesign.Repos
{
    public class RecipeRepository : IRecipeRepository
    {
        private readonly IDbContextFactory<RecipeDbContext> _contextFactory;

        public RecipeRepository(IDbContextFactory<RecipeDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Recipe>> GetAllAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Recipes.AsNoTracking().OrderBy(r => r.Name).ToListAsync();
        }

        public async Task<Recipe?> GetByIdAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Recipes.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<Recipe>> GetByCategoryAsync(RecipeCategory category)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Recipes.AsNoTracking()
                .Where(r => r.Category == category)
                .OrderBy(r => r.Name)
                .ToListAsync();
        }

        public async Task<Recipe> AddAsync(Recipe recipe)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            context.Recipes.Add(recipe);
            await context.SaveChangesAsync();
            return recipe;
        }

        public async Task<bool> UpdateAsync(Recipe recipe)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var exists = await context.Recipes.AnyAsync(r => r.Id == recipe.Id);
            if (!exists)
                return false;

            context.Recipes.Update(recipe);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var recipe = await context.Recipes.FindAsync(id);
            if (recipe is null)
                return false;

            context.Recipes.Remove(recipe);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
