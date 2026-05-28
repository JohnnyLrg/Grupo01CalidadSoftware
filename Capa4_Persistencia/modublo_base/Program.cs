using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa4_Persistencia.modublo_base
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                AccesoSQLServer acceso = new AccesoSQLServer();

                acceso.AbrirConexion();

                Console.WriteLine("TODO FUNCIONA");

                acceso.CerrarConexion();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}
