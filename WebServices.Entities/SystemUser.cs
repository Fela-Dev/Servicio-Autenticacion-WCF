using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
namespace WebServices.Entities
{
    [DataContract]
    public class SystemUser
    {

        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [DataMember]
        public string Id { get; set; }

        [DataMember]
        public string identificacion { get; set; }
        [DataMember]
        public string nombre { get; set; }
        [DataMember]
        public string apellido1 { get; set; }
        [DataMember]
        public string apellido2 { get; set; }
        [DataMember]
        public string correo { get; set; }
        [DataMember]
        public string usuario { get; set; }
        [DataMember]
        public string contrasena { get; set; }
        [DataMember]
        public string estado { get; set; }
        [DataMember]
        public String tipo { get; set; }
    
      
    
    // -------------------------------
        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(identificacion))
                throw new Exception("La identificación es obligatoria.");

            if (!EsNombreValido(nombre))
                throw new Exception("El nombre no puede estar vacío ni contener números o caracteres inválidos.");

            if (!EsNombreValido(apellido1))
                throw new Exception("El primer apellido no puede estar vacío ni contener números o caracteres inválidos.");

            if (!EsNombreValido(apellido2))
                throw new Exception("El segundo apellido no puede estar vacío ni contener números o caracteres inválidos.");

            if (!EsCorreoValido(correo))
                throw new Exception("El correo electrónico no es válido.");

            if (string.IsNullOrWhiteSpace(usuario))
                throw new Exception("El nombre de usuario es obligatorio.");

            if (!EsContrasenaValida(contrasena))
                throw new Exception("La contraseña no cumple con las reglas de seguridad (mínimo 14 caracteres, con mayúscula, minúscula, número y símbolo).");

            if (string.IsNullOrWhiteSpace(estado))
                estado = "activo"; // Por defecto

            if (estado.ToLower() != "activo" && estado.ToLower() != "inactivo")
                throw new Exception("El estado debe ser 'activo' o 'inactivo'.");

            if (string.IsNullOrWhiteSpace(tipo))
                throw new Exception("Debe indicar el tipo de usuario (1 para empleados, 2 para clientes).");

            if (tipo != "1" && tipo != "2")
                throw new Exception("El tipo de usuario debe ser '1' (empleado) o '2' (cliente).");
        }

        // -------------------------------
        // 🔹 VALIDADORES INDIVIDUALES
        // -------------------------------

        private bool EsNombreValido(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return false;

            // Solo letras (mayúsculas, minúsculas) y espacios, sin números ni símbolos
            return Regex.IsMatch(valor.Trim(), @"^[A-Za-zÁÉÍÓÚáéíóúñÑ\s]+$");
        }

        private bool EsCorreoValido(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
                return false;

            // Expresión regular básica de email válido
            return Regex.IsMatch(correo.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private bool EsContrasenaValida(string contrasena)
        {
            if (string.IsNullOrEmpty(contrasena) || contrasena.Length < 14)
                return false;

            bool tieneMayus = contrasena.Any(char.IsUpper);
            bool tieneMinus = contrasena.Any(char.IsLower);
            bool tieneNum = contrasena.Any(char.IsDigit);
            bool tieneEspecial = Regex.IsMatch(contrasena, @"[!@#$%^&*(),.?""':{}|<>_\-]");

            return tieneMayus && tieneMinus && tieneNum && tieneEspecial;
        }
    }
}
/*
 * 
 * _id: ObjectId('690d275b56f2592467dbfb60'),
  identificacion: '3055508377',
  nombre: 'Felipe',
  apellido1: 'Soto',
  apellido2: 'Mora',
  correo: 'felipe@gmail.com',
  usuario: 'felipe123',
  contrasena: '$2a$10$9sQ0....',
  estado: 'activo',
  tipo: 1
}
*/
