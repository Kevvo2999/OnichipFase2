using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Onichip.Models
{
    public class OnichipDbContext : DbContext
    {
        public OnichipDbContext() : base("name=OnichipDB") { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Mascota> Mascotas { get; set; }
    }
}