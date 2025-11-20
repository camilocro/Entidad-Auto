using System.ComponentModel.DataAnnotations;

namespace Tec_Web_Entidad.Models.DTOS
{
    public record CreateAutoDto
    {
        [Required]
        public string Brand { get; set; }
        [Required]
        public string Model { get; set; }
        public int Year { get; set; }
        public double Price { get; set; }
    }
}