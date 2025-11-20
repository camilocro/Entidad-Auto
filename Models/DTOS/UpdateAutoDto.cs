namespace Tec_Web_Entidad.Models.DTOS
{
    public record UpdateAutoDto
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public double Price { get; set; }
    }
}