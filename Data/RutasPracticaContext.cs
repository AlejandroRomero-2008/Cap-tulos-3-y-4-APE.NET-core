using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RutasPractica.Models;

namespace RutasPractica.Data
{
    public class RutasPracticaContext : DbContext
    {
        public RutasPracticaContext (DbContextOptions<RutasPracticaContext> options)
            : base(options)
        {
        }

        public DbSet<RutasPractica.Models.Empleado> Empleado { get; set; } = default!;
        public DbSet<RutasPractica.Models.Oficina> Oficina { get; set; } = default!;
        public DbSet<RutasPractica.Models.Cliente> Cliente { get; set; } = default!;
    }
}
