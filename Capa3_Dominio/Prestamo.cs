using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa3_Dominio
{
    public class Prestamo
    {
        public int PrestamoId { get; set; }
        public Cliente Cliente { get; set; }
        public TipoPrestamo TipoPrestamo { get; set; }
        public Moneda Moneda { get; set; }

        public Analista Analista { get; set; }
        public ModalidadPago ModalidadPago { get; set; }
        public EstadoPrestamo EstadoPrestamo { get; set; }
        public decimal MontoSolicitado { get; set; }
        public int PlazoCuotas { get; set; }
        public decimal TasaTea { get; set; }
        public DateTime FechaDesembolso { get; set; }
        public string DestinoCredito { get; set; }
        public string GarantizaAsociada { get; set; }
        public string ObservacionesPrestamo { get; set; }

    }
}
