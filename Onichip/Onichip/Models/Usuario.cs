using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Onichip.Models
{
    public class Usuario
    {
        public int UsuarioID { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string Rol { get; set; } // Admin, Cliente o Veterinario
        public virtual ICollection<Mascota> Mascotas { get; set; }
    }

}