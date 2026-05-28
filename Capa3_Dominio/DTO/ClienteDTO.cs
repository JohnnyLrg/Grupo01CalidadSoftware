using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa3_Dominio.DTO
{
    public class ClienteDTO
    {
        private int id_cliente;
        private int id_persona;
        private int id_analista;
        private int id_estado_civil;
        private string condicion_laboral;
        private decimal nivel_ingreso;
        private string observaciones_generales;
        private bool estado;

        public int Id_cliente { get => id_cliente; set => id_cliente = value; }
        public int Id_persona { get => id_persona; set => id_persona = value; }
        public int Id_analista { get => id_analista; set => id_analista = value; }
        public int Id_estado_civil { get => id_estado_civil; set => id_estado_civil = value; }
        public string Condicion_laboral { get => condicion_laboral; set => condicion_laboral = value; }
        public decimal Nivel_ingreso { get => nivel_ingreso; set => nivel_ingreso = value; }
        public string Observaciones_generales { get => observaciones_generales; set => observaciones_generales = value; }
        public bool Estado { get => estado; set => estado = value; }

        public int Id_tipo_documento { get; set; }
        public string Numero_documento { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public DateTime Fecha_nacimiento { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public bool Analista_estado { get; set; }

        public string Nombre_completo_analista { get; set; }
        public string Nombre_estado_civil { get; set; }
        public string Nombre_tipo_documento { get; set; }
    }
}
