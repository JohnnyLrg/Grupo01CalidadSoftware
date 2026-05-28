using Capa3_Dominio;
using Capa3_Dominio.DTO;
using Capa4_Persistencia.modublo_base;
using Capa4_Persistencia.modulo_principal;
using Capa4_Persistencia.modulo_principal.clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Capa2_Aplicacion
{
    public class ClienteService
    {
        private readonly ClienteRepositorio clienteRepositorio;
        private readonly AccesoSQLServer conexion;

        public ClienteService()
        {
            conexion = new AccesoSQLServer();
            clienteRepositorio = new ClienteRepositorio(conexion);
        }
        // =========================================================================
        // 1. BUSCAR Y VALIDAR CLIENTE EXISTENTE (RN-05) 
        // =========================================================================

        public void ValidarClienteRegistrado(string searchInput, out string nombreCompleto)
        {
            nombreCompleto = string.Empty;
            conexion.AbrirConexion();

            try
            {
                ClienteDTO clienteDto = clienteRepositorio.BuscarIdClientePorDocumento(searchInput, out nombreCompleto);

                if (clienteDto == null)
                {
                    throw new InvalidOperationException(
                        "Solo se permite modificar la información de un cliente que se encuentre previamente registrado en el sistema."
                    );
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }

        // =========================================================================
        // 2. REGISTRAR UN NUEVO CLIENTE (RN-01, RN-03, RN-07, RN-09)
        // =========================================================================
        public void RegistrarCliente(ClienteDTO dto, List<ContactoDTO> listaContactos = null)
        {
            conexion.IniciarTransaccion();

            try
            {
                
                Cliente nuevoCliente = new Cliente
                {
                    CondicionLaboral = dto.Condicion_laboral,
                    NivelIngreso = dto.Nivel_ingreso,
                    ObservacionesGenerales = dto.Observaciones_generales,
                    Estado = true,
                    Persona = new Persona
                    {
                        NumeroDocumento = dto.Numero_documento,
                        Nombres = dto.Nombres,
                        Apellidos = dto.Apellidos,
                        FechaNacimiento = dto.Fecha_nacimiento,
                        Direccion = dto.Direccion,
                        Telefono = dto.Telefono,
                        Correo = dto.Correo,
                        TipoDocumento = new TipoDocumento { TipoDocumentoId = dto.Id_tipo_documento }
                    },
                    Analista = new Analista
                    {
                        AnalistaId = dto.Id_analista,
                        Estado = dto.Analista_estado
                    },
                    EstadoCivil = new EstadoCivil { EstadoCivilId = dto.Id_estado_civil }
                };

                
                nuevoCliente.ValidarAnalistaCredito();
                nuevoCliente.ValidarCamposObligatorios();

                if (!nuevoCliente.Persona.ValidarDocumentoIdentidad())
                {
                    throw new InvalidOperationException("El formato del documento de identidad no es válido.");
                }

                nuevoCliente.Persona.ValidarMayorEdad();

                
                int idClienteNuevo = clienteRepositorio.CrearCliente(dto);

                
                if (listaContactos != null && listaContactos.Count > 0)
                {
                    foreach (var contacto in listaContactos)
                    {
                        contacto.Id_cliente = idClienteNuevo; 
                        clienteRepositorio.RegistrarContacto(contacto);
                    }
                }

               
                conexion.TerminarTransaccion();
            }
            catch (Exception)
            {
                
                conexion.CancelarTransaccion();
                throw; 
            }
        }


        // =========================================================================
        // 3. MODIFICAR / ACTUALIZAR CLIENTE (RN-03, RN-07)
        // =========================================================================
        public void ModificarCliente(Cliente clienteModificado, ClienteDTO clienteDto)
        {
            conexion.AbrirConexion();

            try
            {
                clienteModificado.ValidarAnalistaCredito();
                clienteModificado.ValidarCamposObligatorios();

                clienteRepositorio.ActualizarCliente(
                    clienteModificado.ClienteId,
                    clienteModificado.CondicionLaboral,
                    clienteModificado.NivelIngreso,
                    clienteModificado.ObservacionesGenerales,
                    clienteModificado.Estado,
                    clienteDto
                );
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }

        // =========================================================================
        // 4. DESACTIVAR / ELIMINAR CLIENTE (RN-06, RN-07)
        // =========================================================================
        //public void DesactivarCliente(int idCliente, Cliente clienteAnalista, bool tienePrestamosActivos)
        //{
        //    conexion.AbrirConexion();
        //    try
        //    {
        //        clienteAnalista.ValidarAnalistaCredito();
        //        clienteAnalista.ValidarRestriccionDesactivacion(tienePrestamosActivos);
        //        clienteRepositorio.DesactivarCliente(idCliente);
        //    }
        //    catch (Exception) 
        //    { 
        //        throw; 
        //    }
        //    finally { 
        //        conexion.CerrarConexion(); 
        //    }
        //}
        public void DesactivarCliente(int idCliente, Cliente clienteAnalista)
        {
            conexion.AbrirConexion();
            try
            {
                // 1. [RN-07] Validación del analista
                clienteAnalista.ValidarAnalistaCredito();

                // 2. Llamamos al método del repositorio que ejecuta el SP 
                // y captura el retorno.
                bool exito = clienteRepositorio.DesactivarCliente(idCliente);

                // 3. Si exito es false, significa que el SP retornó -1 (bloqueado por RN-06)
                if (!exito)
                {
                    throw new InvalidOperationException("No se puede desactivar el cliente porque cuenta " +
                        "con préstamos financieros activos o solicitudes de crédito en evaluación.");
                }
            }
            catch (Exception)
            {
                // Relanzamos la excepción para que el 'Main' la capture y pinte el error en rojo
                throw;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }

        public void ActivarCliente(int idCliente, Cliente clienteAnalista)
        {
            conexion.AbrirConexion();

            try
            {
                // [RN-07] Verificar el analista que está operando la activación
                clienteAnalista.ValidarAnalistaCredito();

                clienteRepositorio.ActivarCliente(idCliente);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ClienteService (Activar): {ex.Message}");
                throw;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }

        public List<ClienteDTO> ListarClientes()
        {
            try
            {
               
                return clienteRepositorio.ListarClientes();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ClienteService (Listar): {ex.Message}");
                throw;
            }
        }

        public void RegistrarOActualizarContacto(ContactoDTO dto)
        {
            // 1. Mapeo a objeto de dominio
            Persona persona = new Persona
            {
                NumeroDocumento = dto.Numero_documento,
                FechaNacimiento = dto.Fecha_nacimiento,
                TipoDocumento = new TipoDocumento { TipoDocumentoId = dto.Id_tipo_documento }
            };

            // 2. Ejecutar validaciones (Reutilizando la lógica centralizada en Persona)
            if (!persona.ValidarDocumentoIdentidad())
            {
                throw new InvalidOperationException("El formato del documento de identidad del contacto no es válido.");
            }

            // AÑADE ESTA LÍNEA para completar la validación de edad
            persona.ValidarMayorEdad();

            // 3. Persistir
            conexion.IniciarTransaccion();
            try
            {
                if (dto.ContactoId == 0)
                    clienteRepositorio.RegistrarContacto(dto);
                else
                    clienteRepositorio.ActualizarContacto(dto);

                conexion.TerminarTransaccion();
            }
            catch (Exception)
            {
                conexion.CancelarTransaccion();
                throw;
            }
        }

        public ContactoDTO ObtenerContactoPorId(int idContacto)
        {
            conexion.AbrirConexion();
            try
            {
                // Llamas al repositorio para obtener el DTO
                return clienteRepositorio.ObtenerContactoPorId(idContacto);
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }



    }


}
