using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa3_Dominio
{
    public class CronogramaPagos
    {
        public int CronogramaId { get; set; }
        public Prestamo Prestamo { get; set; }
        public Analista Analista { get; set; }
        public DateTime FechaGeneracion { get; set; }
        public decimal TeaUsada { get; set; }
        public decimal TeamUsada { get; set; }
        public decimal CuotaFija { get; set; }
        public int PlazoMeses { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal TotalInteres { get; set; }
        public decimal TotalAmortizacion { get; set; }
        public int VersionCronograma { get; set; }


    }
}
