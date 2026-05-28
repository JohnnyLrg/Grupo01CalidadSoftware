using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Capa4_Persistencia.modublo_base;
using Capa4_Persistencia.modulo_principal.clientes;
using Capa3_Dominio.DTO;
namespace Capa1_Presentacion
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

        public List<ClienteDTO> ListarClientes()
        {
            try
            {
                conexion.AbrirConexion();

                return clienteRepositorio.ListarClientes();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Error al listar clientes: {ex.Message}");

                throw;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }
        public ClienteDTO ObtenerCliente(int clienteId)
        {
            try
            {
                conexion.AbrirConexion();

                return clienteRepositorio.ObtenerCliente(clienteId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Error al obtener cliente: {ex.Message}");

                throw;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }

        public void DesactivarCliente(int clienteId)
        {
            try
            {
                conexion.AbrirConexion();

                clienteRepositorio.DesactivarCliente(clienteId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Error al desactivar cliente: {ex.Message}");

                throw;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }
    }
}