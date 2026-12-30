using System.ComponentModel.DataAnnotations;

namespace Oficina.Api.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(8)]
        public string Plate {  get; set; }
        [Range(1900, 2100)]
        public string Year { get; set; }
        [Required]
        [MaxLength(50)]
        public string Model { get; set; }
        [Required]
        [MaxLength(50)]
        public string Brand {  get; set; }
        public int ClientId { get; set; }
        public Client? Client { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
