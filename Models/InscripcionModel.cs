using System.ComponentModel.DataAnnotations;

namespace SistemaEventosDeportivos.Models
{
    public class InscripcionModel
    {
        [Key]
        public int inscripcion_id { get; set; }

        [Required]
        public int evento_id { get; set; }

        [Required]
        public int participante_id { get; set; }

        public DateTime fecha_inscripcion { get; set; }
    }
}