using ProjectITI.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjectITI.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        [StringLength(100, ErrorMessage = "Category Name must be less than 100 characters")]
        public string Name { get; set; }

        [StringLength(500, ErrorMessage = "Description must be less than 500 characters")]
        public string Description { get; set; }

        public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }
}
