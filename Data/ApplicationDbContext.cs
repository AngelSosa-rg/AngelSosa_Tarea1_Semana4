using AngelSosa_Tarea4.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AngelSosa_Tarea4.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
    
        public DbSet<ClienteModel> Clientes { get; set; }
        public DbSet<HabitacionModel> Habitaciones { get; set; }
        public DbSet<ReservaModel> Reservas { get; set; }
        public DbSet<PagoModel> Pagos { get; set; }
        public DbSet<ServicioModel> Servicios { get; set; }
    }
}