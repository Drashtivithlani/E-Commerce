using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace EShop.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string? Title { get; set; }
        public string? Description { get; set; }

        [Required]
        [Range(1,100000)]
        public double Price  { get; set; }
        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        [ValidateNever]
        public Category? Category { get; set; }

        //[ValidateNever]
        //public string? ImageUrl { get; set; }

        public ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

    }
}
