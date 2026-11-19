using System.ComponentModel.DataAnnotations;

namespace BlazorRecipeDesign.Model
{
    public class Recipe
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Ingredient { get; set; }
        [Required]
        public RecipeCategory Category { get; set; }
        [Required]
        public string Instruction { get; set; }
        public string? RecipeImgPath { get; set; }
        [Required]
        public IFormFile RecipeImg { get; set; }
        [Required]
        public double TimeEstimat { get; set; }
        [Required]
        public int Serving {  get; set; }
    }
}
