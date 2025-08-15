using Microsoft.EntityFrameworkCore;
using A8Etapa3.Api.Models;

namespace A8Etapa3.Api.Data
{
    public class AppDb : DbContext
    {
        public AppDb(DbContextOptions<AppDb> options) : base(options) { }
        public DbSet<Solicitud> Solicitudes => Set<Solicitud>();
    }
}
