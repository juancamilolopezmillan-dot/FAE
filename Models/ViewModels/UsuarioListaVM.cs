using System;

namespace FAE.Models.ViewModels
{
    public class UsuarioListaVM
    {
        public string Identificacion { get; set; }
        public string Nombres { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }

        public bool Estado { get; set; }   // ✅ Coincide con la entidad

        public string Direccion { get; set; }
        public string TipoUsuario { get; set; }
    }
}
