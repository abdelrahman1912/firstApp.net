using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace testcoreapp.Models
{
    public class Items
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [DisplayName("The Price")]
        [Range(10,1000, ErrorMessage ="value must correct ")]
        public decimal Price { get; set; }
        public DateTime CreatedDate {  get; set; }=DateTime.Now;
        public string? Imagepath { get; set; }

        [NotMapped]
        public IFormFile clintfile { get; set; }

    }
}
