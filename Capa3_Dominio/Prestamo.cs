using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Data;

namespace Capa3_Dominio
{
    public class Prestamo
    {
        public int PrestamoId { get; set; }
        public Cliente Cliente { get; set; } = new Cliente();
        public TipoPrestamo TipoPrestamo { get; set; } = new TipoPrestamo();
        public Moneda Moneda { get; set; } = new Moneda();
        public Analista Analista { get; set; } = new Analista();
        public ModalidadPago ModalidadPago { get; set; } = new ModalidadPago();
        public EstadoPrestamo EstadoPrestamo { get; set; } = new EstadoPrestamo();
        public decimal MontoSolicitado { get; set; }
        public int PlazoCuotas { get; set; }
        public decimal TasaTea { get; set; }
        public DateTime FechaDesembolso { get; set; }
        public string DestinoCredito { get; set; }
        public string GarantizaAsociada { get; set; }
        public string ObservacionesPrestamo { get; set; }



        // ====== Validaciones de Reglas de Negocio ======

        /// <summary>
        /// RN-02: Valida que los campos obligatorios tengan valores correctos.
        /// </summary>
        public void ValidarCamposObligatorios()
        {
            // Validamos que los IDs no sean cero (si son seleccionados de un ComboBox)
            if (Cliente.ClienteId <= 0) throw new Exception("El cliente es obligatorio.");
            if (TipoPrestamo.TipoPrestamoId <= 0) throw new Exception("El tipo de préstamo es obligatorio.");
            if (Moneda.MonedaId <= 0) throw new Exception("La moneda es obligatoria.");
            if (ModalidadPago.ModalidadPagoId <= 0) throw new Exception("La modalidad de pago es obligatoria.");

            // Validamos datos numéricos
            if (MontoSolicitado <= 0) throw new Exception("El monto solicitado debe ser mayor a cero.");
            if (PlazoCuotas <= 0) throw new Exception("El plazo (número de cuotas) debe ser mayor a cero.");
            if (TasaTea <= 0) throw new Exception("La tasa TEA debe ser mayor a cero.");

            // Validamos la fecha
            if (FechaDesembolso == DateTime.MinValue) throw new Exception("La fecha de desembolso es obligatoria.");
        }

        /// <summary>
        /// RN-04 y RN-05: Valida contra los límites configurados en el tipo de préstamo.
        /// </summary>
        // En Prestamo.cs
        public void ValidarPoliticaCrediticia(decimal minMonto, decimal maxMonto, int maxPlazo, decimal minTasa, decimal maxTasa)
        {
            if (MontoSolicitado < minMonto || MontoSolicitado > maxMonto)
                throw new InvalidOperationException($"El monto debe estar entre {minMonto} y {maxMonto}.");

            if (PlazoCuotas > maxPlazo)
                throw new InvalidOperationException($"El plazo máximo permitido es {maxPlazo} cuotas.");

            if (TasaTea < minTasa || TasaTea > maxTasa)
                throw new InvalidOperationException($"La tasa TEA debe estar entre {minTasa}% y {maxTasa}%.");
        }


        /// <summary>
        /// RN-06: Verifica si el cliente tiene préstamos vencidos.
        /// </summary>
        public void ValidarEstadoCrediticio(bool tieneMora)
        {
            if (tieneMora)
                throw new InvalidOperationException("El cliente tiene préstamos en estado de morosidad y no puede solicitar un nuevo crédito.");
        }

        /// <summary>
        /// RN-08: La fecha de desembolso no puede ser anterior a hoy.
        /// </summary>
        public void ValidarFechaDesembolso()
        {
            // Nota: Se compara .Date para ignorar la hora
            if (FechaDesembolso.Date < DateTime.Today)
                throw new InvalidOperationException("La fecha de desembolso no puede ser una fecha pasada.");
        }
    }
}