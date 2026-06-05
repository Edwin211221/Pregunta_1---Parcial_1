using System.ComponentModel.DataAnnotations;

namespace SistemaEventosDeportivos.Models
{
    public class ParticipanteModel
    {
        [Key]
        public int participante_id { get; set; }

        [Required]
        public string nombre { get; set; }

        [Required]
        public string apellido { get; set; }

        [Required]
        public string email { get; set; }

        public string telefono { get; set; }
    }
}