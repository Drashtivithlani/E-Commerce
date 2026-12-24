using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EShop.Models.ViewModels
{
    public class ProductVM
    {
        public Product Product { get; set; } = new Product();

        public IEnumerable<SelectListItem>? CategoryList { get; set; }
    }
}
