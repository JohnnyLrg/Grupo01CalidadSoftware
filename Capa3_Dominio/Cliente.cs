using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa3_Dominio
{
    public class Cliente
    {
        public int ClienteId { get; set; }
        public Persona Persona { get; set; }
        public Analista Analista { get; set; }
        public EstadoCivil EstadoCivil { get; set; }
        public string CondicionLaboral { get; set; }
        public decimal NivelIngreso { get; set; }
        public string ObservacionesGenerales { get; set; }
        public bool Estado { get; set; }

        // ====== Validaciones de Reglas de Negocio ======

        /// <summary>
        /// RN-01: Para registrar un cliente, este debe ser una persona natural 
        /// legalmente identificada mediante un documento de identidad válido 
        /// (DNI, pasaporte o carnet de extranjería). y ya.
        /// </summary>
        /// 

        

        /// <summary>
        ///RN-02: No se puede registrar un cliente con 
        ///un número de documento de identidad que 
        ///ya exista en el sistema.
        ///
        /// Esto ya se esta validadndo en la base de datos usando el UNIQUE KEY 
        /// en la columna NumeroDocumento de la tabla Persona,
        /// 
        /// <summary>
        //public void ValidarDuplicidadDocumentoIdentidad(List<Cliente> clientesExistentes)
        //{
        //    if (clientesExistentes.Any(c => c.Persona.NumeroDocumento == this.Persona.NumeroDocumento))

        //    {
        //        throw new InvalidOperationException("Ya existe un cliente registrado con el mismo número de documento de identidad.");
        //    }
        //}
        /// <summary>
        ///RN-03: Los campos de entrada obligatorios para registrar o actualizar un cliente son:
        ///tipo de documento, número de documento, nombres, apellidos, fecha de nacimiento, 
        ///estado civil, dirección domiciliaria, teléfono de contacto, correo electrónico, 
        ///condición laboral y nivel de ingresos.
        /// <summary>

        public void ValidarCamposObligatorios()
        {
            // ===== PERSONA =====

            if (Persona.TipoDocumento == null)
            {
                throw new InvalidOperationException("El tipo de documento es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(Persona.NumeroDocumento))
            {
                throw new InvalidOperationException("El número de documento es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(Persona.Nombres))
            {
                throw new InvalidOperationException("Los nombres son obligatorios.");
            }

            if (string.IsNullOrWhiteSpace(Persona.Apellidos))
            {
                throw new InvalidOperationException("Los apellidos son obligatorios.");
            }

            if (Persona.FechaNacimiento == DateTime.MinValue)
            {
                throw new InvalidOperationException("La fecha de nacimiento es obligatoria.");
            }

            if (string.IsNullOrWhiteSpace(Persona.Direccion))
            {
                throw new InvalidOperationException("La dirección domiciliaria es obligatoria.");
            }

            if (string.IsNullOrWhiteSpace(Persona.Telefono))
            {
                throw new InvalidOperationException("El teléfono de contacto es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(Persona.Correo))
            {
                throw new InvalidOperationException("El correo electrónico es obligatorio.");
            }

            // ===== CLIENTE =====

            if (EstadoCivil == null)
            {
                throw new InvalidOperationException("El estado civil es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(CondicionLaboral))
            {
                throw new InvalidOperationException("La condición laboral es obligatoria.");
            }

            if (NivelIngreso <= 0)
            {
                throw new InvalidOperationException("El nivel de ingresos debe ser mayor a cero.");
            }
        }


        /// <summary>
        ///RN-05: Solo se permite modificar la información de un 
        ///cliente que se encuentre previamente registrado en el sistema.
        /// <summary>
        /// 
        public void ValidarClienteRegistrado(bool existeCliente)
        {
            if (!existeCliente)
            {
                throw new InvalidOperationException(
                    "Solo se permite modificar la información de " +
                    "un cliente que se encuentre previamente registrado " +
                    "en el sistema."
                );
            }
        }
        /// <summary>
        ///RN-06: No se puede eliminar un cliente que tenga préstamos 
        ///financieros activos o solicitudes de crédito en evaluación.
        /// <summary>
        public void ValidarRestriccionDesactivacion(bool tienePrestamosActivos)
        {
            if (tienePrestamosActivos)
            {
                throw new InvalidOperationException(
                    "No se puede desactivar el cliente porque cuenta con préstamos " +
                    "financieros activos o solicitudes de crédito en evaluación."
                );
            }
        }

        /// <summary>
        /// RN-07: Las acciones de registrar, modificar o desactivar 
        /// clientes solo pueden ser realizadas por un Analista de Crédito 
        /// autenticado en el sistema.
        /// </summary>
        public void ValidarAnalistaCredito()
        {
            if (Analista == null || !Analista.Estado)
            {
                throw new InvalidOperationException
                (
                    "Debe existir un Analista de Crédito activo."
                );
            }
        }


        /// <summary>
        /// RN-08: No se puede registrar un cliente con un correo 
        /// que ya ha sido registrado previamente por otro cliente activo.
        /// 
        /// Esto ya lo realiza el sistema con una validación en la base de 
        /// datos usando el UNIQUE KEY
        /// </summary>


        /// <summary>
        /// RN-09: Se debe verificar que el cliente tenga 
        /// como mínimo 18 años cumplidos a la fecha del registro.
        /// </summary>
        
        public List<Contacto> Contactos { get; set; } = new List<Contacto>();

        
        public void AgregarContacto(Contacto contacto)
        {
            if (contacto == null) throw new ArgumentNullException("El contacto no puede ser nulo.");
            Contactos.Add(contacto);
        }


    }





}
