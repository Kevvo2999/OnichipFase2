using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Onichip.Models
{
    public class Mascota
    {
        public int MascotaID { get; set; }  
        public string Nombre { get; set; }
        public string Raza { get; set; }
        public string Especie { get; set; }
        public DateTime FechaNacimiento { get; set; }

        // Relación con usuario
        public int UsuarioID { get; set; }
        public virtual Usuario Usuario { get; set; }
    }

}