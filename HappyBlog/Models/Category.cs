using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace HappyBlog.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        [MaxLength(100, ErrorMessage = "Category Name cannot exceed 100 characters")]
        public string Name { get; set; }


        public string? Description { get; set; }


        [ValidateNever]
        public ICollection<Post> Posts { get; set; } = new List<Post>();

    }
}
