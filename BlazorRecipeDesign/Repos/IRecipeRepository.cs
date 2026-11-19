using BlazorRecipeDesign.Model;

namespace BlazorRecipeDesign.Repos
{
    public interface IRecipeRepository
    {
        Task<List<Recipe>> GetAllAsync();
        Task<Recipe?> GetByIdAsync(int id);
        Task<List<Recipe>> GetByCategoryAsync(RecipeCategory category);
        Task<Recipe> AddAsync(Recipe recipe);
        Task<bool> UpdateAsync(Recipe recipe);
        Task<bool> DeleteAsync(int id);
    }
}
