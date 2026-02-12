using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using WebServices.Entities;
namespace EntitiesUtilities
{
    public class XMLHelper
    {
        public  T DeserializeFromXml<T>(string xml)
        {
            try
            {
                xml=Descifrar(xml);

                XmlSerializer serializer = new XmlSerializer(typeof(T));
                using (StringReader reader = new StringReader(xml))
                {
                    return (T)serializer.Deserialize(reader);
                }
            }
            catch(Exception ex)
            {
                throw new ArgumentException("Error con el xml\nError" + ex.Message + "\nXML" + xml);
            }
        }
        public WebServices.Entities.SystemUser CifrarUsuario(SystemUser user)
        {
            /*
             *  [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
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
        public int tipo { get; set; }
             */

            SystemUser usuarioCifrado = new SystemUser
            {
                identificacion = Cifrar2(user.identificacion),
                nombre = Cifrar2(user.nombre),
                apellido1 = Cifrar2(user.apellido1),
                apellido2 = Cifrar2(user.apellido2),
                correo = Cifrar2(user.correo),
                usuario = Cifrar2(user.usuario),
                contrasena = Cifrar2(user.contrasena),
                estado = Cifrar2(user.estado),
                tipo = Cifrar2(user.tipo.ToString())
            };// Mantener como string cifrado
            return usuarioCifrado;
        }
        public WebServices.Entities.SystemUser DeCifrarUsuario2(SystemUser user)
        {
            if (user == null)
                return null;

            SystemUser usuarioDecifrado = new SystemUser
            {
                Id = user.Id,
                identificacion = Descifrar2(user.identificacion),
                nombre = Descifrar2(user.nombre),
                apellido1 = Descifrar2(user.apellido1),
                apellido2 = Descifrar2(user.apellido2),
                correo = Descifrar2(user.correo),
                usuario = Descifrar2(user.usuario),
                contrasena = Descifrar2(user.contrasena),
                estado = Descifrar2(user.estado),
                tipo = Descifrar2(user.tipo)
            };

            // Imprimir para verificar descifrado correcto
            Console.WriteLine("=== Usuario Descifrado (DeCifrarUsuario2) ===");
            Console.WriteLine($"Id: {usuarioDecifrado.Id}");
            Console.WriteLine($"Identificación: {usuarioDecifrado.identificacion}");
            Console.WriteLine($"Nombre: {usuarioDecifrado.nombre}");
            Console.WriteLine($"Apellido1: {usuarioDecifrado.apellido1}");
            Console.WriteLine($"Apellido2: {usuarioDecifrado.apellido2}");
            Console.WriteLine($"Correo: {usuarioDecifrado.correo}");
            Console.WriteLine($"Usuario: {usuarioDecifrado.usuario}");
            Console.WriteLine($"Contraseña: {usuarioDecifrado.contrasena}");
            Console.WriteLine($"Estado: {usuarioDecifrado.estado}");
            Console.WriteLine($"Tipo: {usuarioDecifrado.tipo}");
            Console.WriteLine("=============================================");

            return usuarioDecifrado;
        }

        public WebServices.Entities.SystemUser DeCifrarUsuario(SystemUser user)
        {   
            SystemUser usuarioDecifrado = new SystemUser
            {
                identificacion = Descifrar(user.identificacion),
                nombre = Descifrar(user.nombre),
                apellido1 = Descifrar(user.apellido1),
                apellido2 = Descifrar(user.apellido2),
                correo = Descifrar(user.correo),
                usuario = Descifrar(user.usuario),
                contrasena = Descifrar(user.contrasena),
                estado = Descifrar(user.estado),
                tipo = (Descifrar(user.tipo.ToString()))
            };// Convertir de string cifrado a int
            String nombre=Descifrar( user.nombre);
            Console.Write(usuarioDecifrado);
            return usuarioDecifrado;
        }
        private string Cifrar(string texto)
                {
                    string clave = "AserejeAajejeMiraLoQueSeAvecina123";
                    using (Aes aes = Aes.Create())
                    {
                        aes.Key = Encoding.UTF8.GetBytes(clave.PadRight(32).Substring(0, 32));
                        aes.GenerateIV();
                        byte[] iv = aes.IV;

                        ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                        byte[] buffer = Encoding.UTF8.GetBytes(texto);
                        byte[] encrypted = encryptor.TransformFinalBlock(buffer, 0, buffer.Length);

                        // Concatenar IV + mensaje cifrado y convertir a Base64
                        byte[] mensajeFinal = new byte[iv.Length + encrypted.Length];
                        Array.Copy(iv, 0, mensajeFinal, 0, iv.Length);
                        Array.Copy(encrypted, 0, mensajeFinal, iv.Length, encrypted.Length);

                        return Convert.ToBase64String(mensajeFinal);
                    }
                }
        public string Cifrar2(string texto)// cirad fjo ara permitir busquedas
        {
            string clave = "AserejeAajejeMiraLoQueSeAvecina123";
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(clave.PadRight(32).Substring(0, 32));
                aes.IV = new byte[16]; // IV fijo en ceros
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                byte[] buffer = Encoding.UTF8.GetBytes(texto);
                byte[] encrypted = encryptor.TransformFinalBlock(buffer, 0, buffer.Length);
                return Convert.ToBase64String(encrypted);
            }
        }

        public string Descifrar(string textoCifrado)
        {
            string clave = "AserejeAajejeMiraLoQueSeAvecina123";
            byte[] mensajeBytes = Convert.FromBase64String(textoCifrado);

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(clave.PadRight(32).Substring(0, 32));

                // El IV es siempre los primeros 16 bytes (AES usa IV de 128 bits)
                byte[] iv = new byte[16];
                Array.Copy(mensajeBytes, 0, iv, 0, iv.Length);
                aes.IV = iv;

                int tamanoMensaje = mensajeBytes.Length - iv.Length;
                byte[] mensajeCifrado = new byte[tamanoMensaje];
                Array.Copy(mensajeBytes, iv.Length, mensajeCifrado, 0, tamanoMensaje);

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                byte[] textoPlanoBytes = decryptor.TransformFinalBlock(mensajeCifrado, 0, mensajeCifrado.Length);
                string jijijim= Encoding.UTF8.GetString(textoPlanoBytes);
                return Encoding.UTF8.GetString(textoPlanoBytes);
            }
        }
        public string Descifrar2(string textoCifrado)
        {
            string clave = "AserejeAajejeMiraLoQueSeAvecina123";
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(clave.PadRight(32).Substring(0, 32));
                aes.IV = new byte[16]; // mismo IV fijo usado en Cifrar2
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                byte[] buffer = Convert.FromBase64String(textoCifrado);
                byte[] textoPlanoBytes = decryptor.TransformFinalBlock(buffer, 0, buffer.Length);
                return Encoding.UTF8.GetString(textoPlanoBytes);
            }
        }



    }
}
