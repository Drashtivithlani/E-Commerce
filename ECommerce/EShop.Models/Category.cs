using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EShop.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [DisplayName("Category Name")]
        public string? Name { get; set; }

        [Range(1,100,ErrorMessage ="Range should be between 1 to 100")]
        public int DisplayOrder { get; set; }
    }
}
