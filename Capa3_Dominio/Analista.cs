using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa3_Dominio
{
    public class Analista
    {
        public int AnalistaId { get; set; }
        public Persona Persona { get; set; }
        public bool Estado { get; set; }
    }
}
