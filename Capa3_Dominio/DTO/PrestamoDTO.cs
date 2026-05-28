using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa3_Dominio.DTO
{
    public class PrestamoDTO
    {
        // IDs: Los usamos para lógica y para identificar registros
        public int PrestamoId { get; set; }
        public int ClienteId { get; set; }
        public int TipoPrestamoId { get; set; }
        public int MonedaId { get; set; }
        public int AnalistaId { get; set; }
        public int ModalidadPagoId { get; set; }
        public int EstadoPrestamoId { get; set; }

        // Nombres/Descripciones: Los usamos para mostrar al usuario
        public string ClienteNombre { get; set; }
        public string TipoPrestamoNombre { get; set; }
        public string MonedaNombre { get; set; }
        public string AnalistaNombre { get; set; }
        public string ModalidadPagoNombre { get; set; }
        public string EstadoPrestamoNombre { get; set; }

        // Datos del préstamo
        public decimal MontoSolicitado { get; set; }
        public int PlazoCuotas { get; set; }
        public decimal TasaTea { get; set; }
        public DateTime FechaDesembolso { get; set; }
        public string DestinoCredito { get; set; }
        public string GarantiaAsociada { get; set; }
        public string ObservacionesPrestamo { get; set; }
    }
}
