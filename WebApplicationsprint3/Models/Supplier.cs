using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations;

namespace ProductApp.Api.Models
{
    public class Supplier
    {
        public int SupplierId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Country { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}