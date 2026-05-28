using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa3_Dominio
{
    public class TipoPrestamo
    {
        public int TipoPrestamoId { get; set; }
        public string NombreTipoPrestamo { get; set; }
        public decimal MontoMinimo { get; set; }
        public decimal MontoMaximo { get; set; }
        public int PlazoMaximo { get; set; }
        public decimal TasaMinima { get; set; }
        public decimal TasaMaxima { get; set; }


    }
}
