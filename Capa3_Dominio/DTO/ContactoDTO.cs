using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa3_Dominio.DTO
{
    public class ContactoDTO
    {
        public int ContactoId { get; set; }
        public int Id_persona { get; set; } 
        public int Id_cliente { get; set; }
        public int Id_tipo_contacto { get; set; }

        public int Id_tipo_documento { get; set; }
        public string Numero_documento { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }
        public DateTime Fecha_nacimiento { get; set; }

        public string Observacion { get; set; }
    }
}
