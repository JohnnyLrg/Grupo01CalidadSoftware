using Capa4_Persistencia.modublo_base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Capa3_Dominio.DTO;

namespace Capa4_Persistencia.modulo_principal.clientes
{
    public class ClienteRepositorio
    {
        private readonly AccesoSQLServer _accesoSQ;

        public ClienteRepositorio(AccesoSQLServer accesoSQ)
        {
            _accesoSQ = accesoSQ;
        }


        public int CrearCliente(ClienteDTO cliente)
        {
            // 1. Invocamos tu procedimiento almacenado
            var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_registrar_cliente");

            // 2. Mapeamos exactamente los mismos parámetros que definiste en SQL Server
            comando.Parameters.AddWithValue("@id_tipo_documento", cliente.Id_tipo_documento);
            comando.Parameters.AddWithValue("@numero_documento", cliente.Numero_documento);
            comando.Parameters.AddWithValue("@nombres", cliente.Nombres);
            comando.Parameters.AddWithValue("@apellidos", cliente.Apellidos);
            comando.Parameters.AddWithValue("@telefono", cliente.Telefono ?? (object)DBNull.Value);
            comando.Parameters.AddWithValue("@correo", cliente.Correo);
            comando.Parameters.AddWithValue("@direccion", cliente.Direccion ?? (object)DBNull.Value);
            comando.Parameters.AddWithValue("@fecha_nacimiento", cliente.Fecha_nacimiento);

            comando.Parameters.AddWithValue("@id_analista", cliente.Id_analista);
            comando.Parameters.AddWithValue("@id_estado_civil", cliente.Id_estado_civil);
            comando.Parameters.AddWithValue("@condicion_laboral", cliente.Condicion_laboral);
            comando.Parameters.AddWithValue("@nivel_ingreso", cliente.Nivel_ingreso);
            comando.Parameters.AddWithValue("@observaciones_generales", cliente.Observaciones_generales ?? (object)DBNull.Value);

            // 3. Ejecutamos el comando en la base de datos
            var result = comando.ExecuteScalar();

            if (result != null && result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }

            return 0;
        }


        public void ActualizarCliente(int clienteId, string condicionLaboral, decimal nivelIngreso, string observacionesGenerales, bool estado, ClienteDTO cliente)
        {
            
                var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_actualizar_cliente");
                comando.Parameters.AddWithValue("@id_cliente", clienteId);
                comando.Parameters.AddWithValue("@id_persona", (object)cliente.Id_persona);
                comando.Parameters.AddWithValue("@id_analista", (object)cliente.Id_analista);
                comando.Parameters.AddWithValue("@id_estado_civil", (object)cliente.Id_estado_civil);
                comando.Parameters.AddWithValue("@condicion_laboral", condicionLaboral);
                comando.Parameters.AddWithValue("@nivel_ingreso", nivelIngreso);
                comando.Parameters.AddWithValue("@observaciones_generales", observacionesGenerales ?? (object)DBNull.Value);
                comando.Parameters.AddWithValue("@estado", estado);

                comando.ExecuteNonQuery();

        }



        public bool DesactivarCliente(int idCliente)
        {
            var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_desactivar_clientes");
            comando.Parameters.AddWithValue("@id_cliente", idCliente);

            // Configura el parámetro para recibir el valor de retorno del SP
            var returnParameter = comando.Parameters.Add("@ReturnVal", SqlDbType.Int);
            returnParameter.Direction = ParameterDirection.ReturnValue;

            comando.ExecuteNonQuery();

            // Ahora el método devuelve true si el SP retornó 1, false si retornó -1
            return (int)returnParameter.Value == 1;
        }


        public void ActivarCliente(int clienteId)
        {
            
            var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_activar_clientes");

            comando.Parameters.AddWithValue("@id_cliente", clienteId);

            comando.ExecuteNonQuery();
        }


        public ClienteDTO ObtenerCliente(int clienteId)
        {
            ClienteDTO cliente = null;

            try
            {
                var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_obtener_cliente");

                comando.Parameters.AddWithValue("@id_cliente", clienteId);

                using (var reader = comando.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        cliente = new ClienteDTO
                        {
                            Id_cliente = reader.GetInt32(reader.GetOrdinal("id_cliente")),
                            Id_persona = reader.GetInt32(reader.GetOrdinal("id_persona")),
                            Id_analista = reader.GetInt32(reader.GetOrdinal("id_analista")),
                            Id_estado_civil = reader.GetInt32(reader.GetOrdinal("id_estado_civil")),
                            
                            Condicion_laboral = reader["condicion_laboral"].ToString(),

                            Nivel_ingreso = reader.GetDecimal(reader.GetOrdinal("nivel_ingreso")),

                            Observaciones_generales =
                                reader["observaciones_generales"]?.ToString(),

                            Estado = reader.GetBoolean(reader.GetOrdinal("estado"))
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Error al obtener cliente: {ex.Message}");

                throw;
            }

            return cliente;
        }

        public List<ClienteDTO> ListarClientes()
        {
            var clientes = new List<ClienteDTO>();

            try
            {
                var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_listar_clientes");

                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clientes.Add(new ClienteDTO
                        {
                            
                            Id_cliente = Convert.ToInt32(reader["id_cliente"]),
                            Id_persona = Convert.ToInt32(reader["id_persona"]),
                            Id_analista = Convert.ToInt32(reader["id_analista"]),
                            Id_estado_civil = Convert.ToInt32(reader["id_estado_civil"]),

                            
                            Condicion_laboral = reader["condicion_laboral"].ToString(),
                            Nivel_ingreso = reader.IsDBNull(reader.GetOrdinal("nivel_ingreso")) ? 0 : Convert.ToDecimal(reader["nivel_ingreso"]),
                            Observaciones_generales = reader["observaciones_generales"]?.ToString(),
                            Estado = Convert.ToBoolean(reader["estado"]),

                            
                            Id_tipo_documento = Convert.ToInt32(reader["id_tipo_documento"]),
                            Numero_documento = reader["numero_documento"].ToString(),
                            Nombres = reader["nombres"].ToString(),
                            Apellidos = reader["apellidos"].ToString(),
                            Fecha_nacimiento = Convert.ToDateTime(reader["fecha_nacimiento"]),
                            Direccion = reader["direccion"].ToString(),
                            Telefono = reader["telefono"].ToString(),
                            Correo = reader["correo"].ToString(),

                            
                            Nombre_completo_analista = reader["nombre_completo_analista"].ToString(),
                            Nombre_estado_civil = reader["nombre_estado_civil"].ToString(),
                            Nombre_tipo_documento = reader["nombre_tipo_documento"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al listar clientes: {ex.Message}");
                throw new Exception("Ocurrió un error al listar los clientes.", ex);
            }

            return clientes;
        }
        public ClienteDTO BuscarIdClientePorDocumento(string numeroDocumento, out string nombreCliente)
        {
            ClienteDTO cliente = null;
            nombreCliente = string.Empty; // Valor por defecto obligatorio para los parámetros 'out'

            try
            {
                // 1. Invocar el procedimiento de búsqueda intermedia por DNI/Pasaporte
                var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_BuscarClientePorDocumento");

                // 2. Pasar el parámetro de texto correspondiente
                comando.Parameters.AddWithValue("@numero_documento", numeroDocumento);

                // 3. Registrar el parámetro OUTPUT para traer el nombre completo desde SQL
                SqlParameter paramNombre = new SqlParameter("@nombre_completo", SqlDbType.VarChar, 250);
                paramNombre.Direction = ParameterDirection.Output;
                comando.Parameters.Add(paramNombre);

                using (var reader = comando.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Tu reader se queda idéntico y ligero como querías
                        cliente = new ClienteDTO
                        {
                            Id_cliente = reader.GetInt32(reader.GetOrdinal("id_cliente")),
                            Id_persona = reader.GetInt32(reader.GetOrdinal("id_persona")),
                        };
                    }
                }

                // 4. Después de cerrar el reader, recuperamos el texto asignado al parámetro OUTPUT
                if (paramNombre.Value != DBNull.Value)
                {
                    nombreCliente = paramNombre.Value.ToString();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Error al buscar ID de cliente por documento: {ex.Message}");

                throw;
            }

            return cliente;
        }
        public void RegistrarContacto(ContactoDTO dto)
        {
            var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_registrar_contacto");

            // Parámetros de conexión y tipo
            comando.Parameters.AddWithValue("@id_cliente", dto.Id_cliente);
            comando.Parameters.AddWithValue("@id_tipo_contacto", dto.Id_tipo_contacto);
            comando.Parameters.AddWithValue("@observacion", dto.Observacion ?? (object)DBNull.Value);

            // Parámetros de la persona del contacto
            comando.Parameters.AddWithValue("@id_tipo_documento", dto.Id_tipo_documento);
            comando.Parameters.AddWithValue("@numero_documento", dto.Numero_documento);
            comando.Parameters.AddWithValue("@nombres", dto.Nombres);
            comando.Parameters.AddWithValue("@apellidos", dto.Apellidos);
            comando.Parameters.AddWithValue("@telefono", dto.Telefono ?? (object)DBNull.Value);
            comando.Parameters.AddWithValue("@correo", dto.Correo ?? (object)DBNull.Value);
            comando.Parameters.AddWithValue("@direccion", dto.Direccion ?? (object)DBNull.Value);
            comando.Parameters.AddWithValue("@fecha_nacimiento", dto.Fecha_nacimiento);

            comando.ExecuteNonQuery();
        }



        public void ActualizarContacto(ContactoDTO dto)
        {
            var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_actualizar_contacto");

            // Identificadores (Los usamos para el WHERE en el UPDATE)
            comando.Parameters.AddWithValue("@id_contacto", dto.ContactoId);
            comando.Parameters.AddWithValue("@id_persona", dto.Id_persona);

            // Datos de la persona (Los usamos para el SET en el UPDATE de persona)
            comando.Parameters.AddWithValue("@id_tipo_documento", dto.Id_tipo_documento);
            comando.Parameters.AddWithValue("@numero_documento", dto.Numero_documento);
            comando.Parameters.AddWithValue("@nombres", dto.Nombres);
            comando.Parameters.AddWithValue("@apellidos", dto.Apellidos);
            comando.Parameters.AddWithValue("@telefono", dto.Telefono ?? (object)DBNull.Value);
            comando.Parameters.AddWithValue("@correo", dto.Correo ?? (object)DBNull.Value);
            comando.Parameters.AddWithValue("@direccion", dto.Direccion ?? (object)DBNull.Value);
            comando.Parameters.AddWithValue("@fecha_nacimiento", dto.Fecha_nacimiento);

            // Datos del contacto (Los usamos para el SET en el UPDATE de contacto)
            comando.Parameters.AddWithValue("@id_tipo_contacto", dto.Id_tipo_contacto);
            comando.Parameters.AddWithValue("@observacion", dto.Observacion ?? (object)DBNull.Value);

            comando.ExecuteNonQuery();
        }

        public ContactoDTO ObtenerContactoPorId(int idContacto)
        {
            var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_obtener_contacto_por_id");
            comando.Parameters.AddWithValue("@id_contacto", idContacto);

            using (var lector = comando.ExecuteReader())
            {
                if (lector.Read())
                {
                    return new ContactoDTO
                    {
                        ContactoId = (int)lector["id_contacto"],
                        Id_cliente = (int)lector["id_cliente"],
                        Id_tipo_contacto = (int)lector["id_tipo_contacto"],
                        Observacion = lector["observacion"].ToString(),
                        Id_tipo_documento = (int)lector["id_tipo_documento"],
                        Numero_documento = lector["numero_documento"].ToString(),
                        Nombres = lector["nombres"].ToString(),
                        Apellidos = lector["apellidos"].ToString(),
                        Telefono = lector["telefono"].ToString(),
                        Correo = lector["correo"].ToString(),
                        Direccion = lector["direccion"].ToString(),
                        Fecha_nacimiento = (DateTime)lector["fecha_nacimiento"]
                    };
                }
            }
            return null;
        }













    }



}
