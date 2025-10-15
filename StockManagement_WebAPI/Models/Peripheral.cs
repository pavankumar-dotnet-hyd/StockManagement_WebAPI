using System.ComponentModel.DataAnnotations;

namespace StockManagement_WebAPI.Models
{
    public class Peripheral
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        
        public string Category { get; set; }

        [Range(1,double.MaxValue, ErrorMessage ="Quanitity must be greater than zero.")]
        public int QuantityInStock { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessage = "Quanitity must be greater than zero.")]
        public decimal Price { get; set; }

        public DateTime AddedDate  { get; set; }
    }
}
