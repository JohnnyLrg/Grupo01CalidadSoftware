using Capa4_Persistencia.modublo_base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Capa3_Dominio.DTO;

namespace Capa4_Persistencia.modulo_principal.prestamos
{
    public class PrestamoRepositorio
    {
        private readonly AccesoSQLServer _accesoSQ;

        public PrestamoRepositorio(AccesoSQLServer accesoSQ)
        {
            _accesoSQ = accesoSQ;
        }

        public int RegistrarPrestamo(PrestamoDTO dto)
        {
            // 1. Invocamos el SP que definimos previamente
            var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_registrar_prestamo");

            // 2. Mapeo de parámetros
            comando.Parameters.AddWithValue("@id_cliente", dto.ClienteId);
            comando.Parameters.AddWithValue("@id_tipo_prestamo", dto.TipoPrestamoId);
            comando.Parameters.AddWithValue("@id_moneda", dto.MonedaId);
            comando.Parameters.AddWithValue("@id_analista", dto.AnalistaId);
            comando.Parameters.AddWithValue("@id_modalidad_pago", dto.ModalidadPagoId);
            comando.Parameters.AddWithValue("@id_estado_prestamo", dto.EstadoPrestamoId);
            comando.Parameters.AddWithValue("@monto_solicitado", dto.MontoSolicitado);
            comando.Parameters.AddWithValue("@plazo_cuotas", dto.PlazoCuotas);
            comando.Parameters.AddWithValue("@tasa_tea", dto.TasaTea);
            comando.Parameters.AddWithValue("@fecha_desembolso", dto.FechaDesembolso);

            // Manejo de nulos para campos opcionales
            comando.Parameters.AddWithValue("@destino_credito", (object)dto.DestinoCredito ?? DBNull.Value);
            comando.Parameters.AddWithValue("@garantia_asociada", (object)dto.GarantiaAsociada ?? DBNull.Value);
            comando.Parameters.AddWithValue("@observaciones_prestamo", (object)dto.ObservacionesPrestamo ?? DBNull.Value);

            // 3. Ejecución
            var result = comando.ExecuteScalar();

            if (result != null && result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }

            return 0;
        }

        public List<PrestamoDTO> ListarPrestamos()
        {
            var lista = new List<PrestamoDTO>();
            var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_listar_prestamos");

            using (var reader = comando.ExecuteReader())
            {
                while (reader.Read())
                {
                    lista.Add(new PrestamoDTO
                    {
                        PrestamoId = Convert.ToInt32(reader["id_prestamo"]),
                        ClienteId = Convert.ToInt32(reader["id_cliente"]),
                        ClienteNombre = reader["cliente_nombre"].ToString(),
                        TipoPrestamoNombre = reader["nombre_prestamo"].ToString(),
                        MonedaNombre = reader["nombre_moneda"].ToString(),
                        AnalistaNombre = reader["analista_nombre"].ToString(),
                        ModalidadPagoNombre = reader["nombre_modalidad_pago"].ToString(),
                        EstadoPrestamoNombre = reader["nombre_estado_prestamo"].ToString(),
                        MontoSolicitado = Convert.ToDecimal(reader["monto_solicitado"]),
                        PlazoCuotas = Convert.ToInt32(reader["plazo_cuotas"]),
                        TasaTea = Convert.ToDecimal(reader["tasa_tea"]),
                        FechaDesembolso = Convert.ToDateTime(reader["fecha_desembolso"]),
                        DestinoCredito = reader["destino_credito"].ToString(),
                        GarantiaAsociada = reader["garantia_asociada"].ToString(),
                        ObservacionesPrestamo = reader["observaciones_prestamo"].ToString()
                    });
                }
            }
            return lista;
        }
        public bool TienePrestamosEnMora(int clienteId)
        {
            // Usamos el SP sp_verificar_morosidad_cliente que definimos antes
            var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_verificar_morosidad_cliente");
            comando.Parameters.AddWithValue("@id_cliente", clienteId);

            // Si el conteo es mayor a 0, significa que tiene mora
            int cantidadMora = Convert.ToInt32(comando.ExecuteScalar());
            return cantidadMora > 0;
        }

        public DataTable ObtenerCondicionesTipoPrestamo(int idTipoPrestamo)
        {
            var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_obtener_condiciones_tipo_prestamo");
            comando.Parameters.AddWithValue("@id_tipo_prestamo", idTipoPrestamo);

            DataTable dt = new DataTable();
            using (var reader = comando.ExecuteReader())
            {
                dt.Load(reader);
            }
            return dt;
        }

        public List<PrestamoDTO> ListarPrestamosPorCliente(int idCliente)
        {
            var lista = new List<PrestamoDTO>();
            var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_listar_prestamos_por_cliente");

            comando.Parameters.AddWithValue("@id_cliente", idCliente);

            using (var reader = comando.ExecuteReader())
            {
                while (reader.Read())
                {
                    lista.Add(new PrestamoDTO
                    {
                        PrestamoId = Convert.ToInt32(reader["id_prestamo"]),
                        TipoPrestamoNombre = reader["nombre_prestamo"].ToString(),
                        MontoSolicitado = Convert.ToDecimal(reader["monto_solicitado"]),
                        EstadoPrestamoNombre = reader["nombre_estado_prestamo"].ToString()
                    });
                }
            }
            return lista;
        }
        public PrestamoDTO ObtenerPrestamoPorId(int idPrestamo)
        {
            var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_obtener_prestamo_por_id");
            comando.Parameters.AddWithValue("@id_prestamo", idPrestamo);

            using (var reader = comando.ExecuteReader())
            {
                if (reader.Read())
                {
                    return new PrestamoDTO
                    {
                        PrestamoId = Convert.ToInt32(reader["id_prestamo"]),
                        ClienteId = Convert.ToInt32(reader["id_cliente"]),
                        TipoPrestamoId = Convert.ToInt32(reader["id_tipo_prestamo"]),
                        MonedaId = Convert.ToInt32(reader["id_moneda"]),
                        AnalistaId = Convert.ToInt32(reader["id_analista"]),
                        ModalidadPagoId = Convert.ToInt32(reader["id_modalidad_pago"]),
                        EstadoPrestamoId = Convert.ToInt32(reader["id_estado_prestamo"]),
                        MontoSolicitado = Convert.ToDecimal(reader["monto_solicitado"]),
                        PlazoCuotas = Convert.ToInt32(reader["plazo_cuotas"]),
                        TasaTea = Convert.ToDecimal(reader["tasa_tea"]),
                        FechaDesembolso = Convert.ToDateTime(reader["fecha_desembolso"]),
                        
                        DestinoCredito = reader["destino_credito"] != DBNull.Value ? reader["destino_credito"].ToString() : string.Empty,
                        GarantiaAsociada = reader["garantia_asociada"] != DBNull.Value ? reader["garantia_asociada"].ToString() : string.Empty,
                        ObservacionesPrestamo = reader["observaciones_prestamo"] != DBNull.Value ? reader["observaciones_prestamo"].ToString() : string.Empty
                    };
                }
            }
            return null;
        }

        public void ActualizarEstadoPrestamo(int idPrestamo, int idEstado)
        {
            var comando = _accesoSQ.ObtenerComandoDeProcedimiento("sp_actualizar_estado_prestamo");
            comando.Parameters.AddWithValue("@id_prestamo", idPrestamo);
            comando.Parameters.AddWithValue("@id_estado_nuevo", idEstado);
            comando.ExecuteNonQuery();
        }
    }
}
