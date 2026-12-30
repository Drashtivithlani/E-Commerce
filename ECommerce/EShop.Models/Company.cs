using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EShop.Models
{
    public class Company
    {
        public int Id { get; set; }

        [Required]
        public string? CompanyName { get; set; }

        public string? City { get; set; }

    }
}
