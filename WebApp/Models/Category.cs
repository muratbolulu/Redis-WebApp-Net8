using System.Text.Json.Serialization;

namespace WebApp.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public int? ParentCategoryId { get; set; }
        
        [JsonIgnore]
        public Category? ParentCategory { get; set; }
        
        [JsonIgnore]
        public List<Category> SubCategories { get; set; } = new List<Category>();
        
        public int ProductCount { get; set; }
        public int Level { get; set; }
    }
}

