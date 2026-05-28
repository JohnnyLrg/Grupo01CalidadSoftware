using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa3_Dominio
{
    public class Persona
    {
        public int PersonaId { get; set; }
        public TipoDocumento TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }

        public DateTime FechaNacimiento { get; set; }

        public bool ValidarDocumentoIdentidad()
        {
            // Accedemos a las propiedades directamente
            int tipoDocumentoId = TipoDocumento.TipoDocumentoId;
            string numero = NumeroDocumento;

            if (string.IsNullOrWhiteSpace(numero)) return false;

            switch (tipoDocumentoId)
            {
                case 1: // DNI
                    return numero.Length == 8 && EsSoloNumeros(numero);
                case 2: // Carnet de Extranjería
                    return numero.Length >= 9 && numero.Length <= 12 && numero.All(char.IsLetterOrDigit);
                case 3: // Pasaporte
                    return numero.Length >= 8 && numero.Length <= 12 && numero.All(char.IsLetterOrDigit);
                default:
                    return false;
            }
        }

        public bool EsSoloNumeros(string valor)
        {
            return valor.All(char.IsDigit); // Versión más corta usando LINQ
        }

        public int ObtenerEdad()
        {
            int edad = DateTime.Today.Year - FechaNacimiento.Year;

            if (FechaNacimiento.Date > DateTime.Today.AddYears(-edad))
            {
                edad--;
            }
            return edad;
        }

        public void ValidarMayorEdad()
        {
            if (FechaNacimiento == DateTime.MinValue)
            {
                throw new InvalidOperationException("La fecha de nacimiento es obligatoria.");
            }

            if (ObtenerEdad() < 18)
            {
                throw new InvalidOperationException("La persona debe ser mayor de edad.");
            }
        }
    }


}
