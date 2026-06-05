using System.ComponentModel.DataAnnotations;

namespace SistemaEventosDeportivos.Models
{
    public class EventoModel
    {
        [Key]
        public int evento_id { get; set; }

        [Required]
        public string nombre { get; set; }

        [Required]
        public DateTime fecha { get; set; }

        public string ubicacion { get; set; }

        public string descripcion { get; set; }
    }
}