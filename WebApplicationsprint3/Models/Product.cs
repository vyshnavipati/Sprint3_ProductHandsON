using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductApp.Api.Models
{
    public class Product
    {

        public int Id { get; set; }

        [Required]
        [RegularExpression(@"[A-Z][A-Za-z\s]+", ErrorMessage = "Name should be Alphabets")]
        public string Name { get; set; }
        public string Description { get; set; }

        [Precision(18, 2)]
        public decimal Price { get; set; }

        public int Stock { get; set; }

        public int SupplierId { get; set; }
        // [ForeignKey("SupplierId")]

        //Navigation property - relationship
        public Supplier Supplier { get; set; }

    }
}