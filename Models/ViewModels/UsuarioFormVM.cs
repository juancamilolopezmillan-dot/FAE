using System;
using System.ComponentModel.DataAnnotations;

namespace FAE.Models.ViewModels
{
    public class UsuarioFormVM
    {
        public int IdUsuario { get; set; }

        public int Identificacion { get; set; }
        public string Nombres { get; set; }
        public DateTime FechaNacimiento { get; set; }

        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }

        public bool Estado { get; set; }   // ✅ bool
        public int IdRol { get; set; }     // ✅ int
    }
}
