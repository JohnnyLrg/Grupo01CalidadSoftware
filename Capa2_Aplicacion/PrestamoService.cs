using Capa3_Dominio;
using Capa3_Dominio.DTO;
using Capa4_Persistencia.modublo_base;
using Capa4_Persistencia.modulo_principal.clientes;
using Capa4_Persistencia.modulo_principal.prestamos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa2_Aplicacion
{
    public class PrestamoService
    {
        private readonly PrestamoRepositorio _prestamoRepo;
        private readonly ClienteRepositorio _clienteRepo;
        private readonly AccesoSQLServer _conexion;

        public PrestamoService()
        {
            _conexion = new AccesoSQLServer();
            _prestamoRepo = new PrestamoRepositorio(_conexion);
            _clienteRepo = new ClienteRepositorio(_conexion);
        }

        public void Registrar(PrestamoDTO dto)
        {
            _conexion.AbrirConexion(); 
            try
            {
                // 1. Validar RN-01: El cliente debe existir y estar activo
                var cliente = _clienteRepo.ObtenerCliente(dto.ClienteId);
                if (cliente == null || !cliente.Estado)
                    throw new InvalidOperationException("El cliente no está registrado o no se encuentra activo.");

                // 2. Instanciar entidad de Dominio
                var prestamo = new Prestamo
                {
                    MontoSolicitado = dto.MontoSolicitado,
                    PlazoCuotas = dto.PlazoCuotas,
                    TasaTea = dto.TasaTea,
                    FechaDesembolso = dto.FechaDesembolso
                    // Asigna los otros objetos si los necesitas para validaciones internas
                };
                
                prestamo.Cliente.ClienteId = dto.ClienteId;
                prestamo.TipoPrestamo.TipoPrestamoId = dto.TipoPrestamoId;
                prestamo.Moneda.MonedaId = dto.MonedaId;
                prestamo.ModalidadPago.ModalidadPagoId = dto.ModalidadPagoId;

                // 3. Validar reglas de la entidad (RN-02, RN-04, RN-05, RN-08)
                prestamo.ValidarCamposObligatorios();
                prestamo.ValidarFechaDesembolso();

                // Validar Políticas (RN-04, RN-05)
                var dtCondiciones = _prestamoRepo.ObtenerCondicionesTipoPrestamo(dto.TipoPrestamoId);
                if (dtCondiciones.Rows.Count > 0)
                {
                    var row = dtCondiciones.Rows[0];
                    prestamo.ValidarPoliticaCrediticia(
                        Convert.ToDecimal(row["monto_minimo"]),
                        Convert.ToDecimal(row["monto_maximo"]),
                        Convert.ToInt32(row["plazo_maximo"]),
                        Convert.ToDecimal(row["tasa_minima"]),
                        Convert.ToDecimal(row["tasa_maxima"])
                    );
                }
                else
                    throw new InvalidOperationException("No se encontraron políticas para el tipo de préstamo seleccionado.");

                // 4. Validar RN-06: Morosidad
                bool tieneMora = _prestamoRepo.TienePrestamosEnMora(dto.ClienteId);
                prestamo.ValidarEstadoCrediticio(tieneMora);

                // 5. Persistir (RN-07: Se asume validación de sesión en la capa superior)
                _prestamoRepo.RegistrarPrestamo(dto);
                _conexion.TerminarTransaccion();
            }
            catch (Exception)
            {
                _conexion.CancelarTransaccion();
                throw;
            }
            finally
            {
                _conexion.CerrarConexion();
            }
        }

        public PrestamoDTO ObtenerPrestamo(int id)
        {
            _conexion.AbrirConexion();
            try 
            { 
                return _prestamoRepo.ObtenerPrestamoPorId(id); 
            }
            finally 
            { 
                _conexion.CerrarConexion(); 
            }
        }

        public void CambiarEstado(int id, int nuevoEstadoId)
        {
            _conexion.AbrirConexion();
            try 
            { 
                _prestamoRepo.ActualizarEstadoPrestamo(id, nuevoEstadoId); 
            }
            finally 
            { _conexion.CerrarConexion(); 
            }
        }






    }
}
