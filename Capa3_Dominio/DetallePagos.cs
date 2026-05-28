using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa3_Dominio
{
    public class DetallePagos
    {
        public int DetallePagoId { get; set; }
        public CronogramaPagos CronogramaPagos { get; set; }
        public EstadoPago EstadoPago { get; set; }
        public int NumeroCuota { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal Interes { get; set; }
        public decimal Amortizacion { get; set; }
        public decimal MontoCuota { get; set; }
        public decimal SaldoPendiente { get; set; }


    }
}
