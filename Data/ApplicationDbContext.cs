using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SistemaEventosDeportivos.Models;

namespace SistemaEventosDeportivos.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<EventoModel> Eventos { get; set; }

        public DbSet<ParticipanteModel> Participantes { get; set; }

        public DbSet<InscripcionModel> Inscripciones { get; set; }
    }
}