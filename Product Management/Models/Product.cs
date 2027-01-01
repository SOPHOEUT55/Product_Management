using System.ComponentModel.DataAnnotations;

namespace Product_Management.Models
{
    public class Product
    {
        [Key]
       
        public int Id { get; set; }
        [Required]
        
        public string? Name { get; set; }
        [Required]
        public string? Description { get; set; }
        [Required]
        
        public double Price { get; set; }
        public string? Imagepath { get; set; }
    }
}
