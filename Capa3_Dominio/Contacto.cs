using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa3_Dominio
{
    public class Contacto
    {
        public int ContactoId { get; set; }
        public Cliente Cliente { get; set; }
        public Persona Persona { get; set; }
        public TipoContacto TipoContacto { get; set; }

    }
}
