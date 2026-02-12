using System.Security.Cryptography;
using System.ServiceModel.Channels;
using System.Text;

namespace ClienteWS2
{
    public class Class1
    {
        string xmlInsertUser = @"<SystemUser>
                                <identificacion>69</identificacion>
                                <nombre>Don felipe</nombre>
                                <apellido1>Soto</apellido1>
                                <apellido2>Mora</apellido2>
                                <correo>felipe@gmail.com</correo>
                                <usuario>felipe123</usuario>
                                <contrasena>123456</contrasena>
                                <estado>inactivo</estado>
                                <tipo>1</tipo>
                             </SystemUser>";
        public void LlamarServicio()
        {

            using (var ser = new ServiceReference1.ServiceAuntenticadorClient())
            {
                var resultado = ser.ISInsertarUsuarioAsync(xmlInsertUser);
                Console.WriteLine("Resultado: " + resultado);
                if (resultado.Result.Resultado)
                {
                    Console.WriteLine("Usuario insertado correctamente.");
                }
                else
                {
                    throw new Exception("Error en la llamada al servicio: " + resultado.Result.Mensaje);
                }
            }
        }
        public Usuario MapearUsuario(ServiceReference1.SystemUser user)
        {
            if (user == null) return null;

            return new Usuario
            {
                
                identificacion = user.identificacion,
                nombre = user.nombre,
                apellido1 = user.apellido1,
                apellido2 = user.apellido2,
                correo = user.correo,
                usuario = user.usuario,
                contrasena = user.contrasena,
                estado = user.estado,
                tipo = user.tipo
            };
        }

        public Usuario ConsultaUsuario(String id)
        {
            using(var ser = new ServiceReference1.ServiceAuntenticadorClient())
            {

                var resultado = ser.ConsultaUsuarioAsync(id,"");
                
                Console.WriteLine("Resultado: " + resultado);
                if (resultado.Result.Resultado)
                {
                    Usuario usuarioLocal = MapearUsuario(resultado.Result.usuarioDatos);
                    return usuarioLocal;
                }
                else
                {
                    throw new Exception("Error en la llamada al servicio: " + resultado.Result.Mensaje);
                }
            }
        }
        public String GenerarXml(
            String identificacion="x",
            String nombre="x",
            String apellido1="x",
            String apellido2="",
            String correo="x",   
            String usuario="x",
            String contrasena ="x",
            String estado="xxx",
            String tipo= "0"
            )
        {
             String xml = $@"<SystemUser>
                                <identificacion>{identificacion}</identificacion>
                                <nombre>{nombre}</nombre>
                                <apellido1>{apellido1}</apellido1>
                                <apellido2>{apellido2}</apellido2>
                                <correo>{correo}</correo>
                                <usuario>{usuario}</usuario>
                                <contrasena>{contrasena}</contrasena>
                                <estado>{estado}</estado>
                                <tipo>{tipo}</tipo>
                             </SystemUser>";
            return Cifrar(xml);
        }
        public String ValidarUsuario(String Xml)
        {
            try {
                using (var ser = new ServiceReference1.ServiceAuntenticadorClient())
                {
                    var resultado = ser.ISAuntenticarUsuarioAsync(Xml);
                    Console.WriteLine("Resultado: " + resultado);
                    if (resultado.Result.Resultado)
                    {
                        //return "s";
                        return resultado.Result.idCliente;
                    }
                    else
                    {
                        throw new Exception("Error en la llamada al servicio: " + resultado.Result.Mensaje + "<-");
                    }
                }
            }
            catch(Exception ex)
            {

                throw;
            }
           
        }
        public String InsertarUsuario(String Xml)
        {
            try
            {
                using (var ser = new ServiceReference1.ServiceAuntenticadorClient())
                {
                    var resultado = ser.ISInsertarUsuarioAsync(Xml);
                    Console.WriteLine("Resultado: " + resultado);
                    if (resultado.Result.Resultado)
                    {
                        return resultado.Result.Mensaje;
                    }
                    else
                    {
                        throw new Exception("Error en la llamada al servicio: " + resultado.Result.Mensaje);
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public String ActualizarUsuario(String Xml,String id)
        {
            try
            {
                using (var ser = new ServiceReference1.ServiceAuntenticadorClient())
                {
                    var resultado = ser.ISUpdateUsuarioAsync(Xml,id);
                    Console.WriteLine("Resultado: " + resultado);
                    if (resultado.Result.Resultado)
                    {
                        return resultado.Result.Mensaje;
                    }
                    else
                    {
                        throw new Exception("Error en la llamada al servicio: " + resultado.Result.Mensaje);
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public String CambiarEstadoUsuario(String Xml)
        {
            try
            {
                using (var ser = new ServiceReference1.ServiceAuntenticadorClient())
                {
                    var resultado = ser.ISCambiarEstadoUsuarioAsync(Xml);
                    Console.WriteLine("Resultado: " + resultado);
                    if (resultado.Result.Resultado)
                    {
                        return resultado.Result.Mensaje;
                    }
                    else
                    {
                        throw new Exception("Error en la llamada al servicio: " + resultado.Result.Mensaje);
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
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
        private string Descifrar(string textoCifrado)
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

                return Encoding.UTF8.GetString(textoPlanoBytes);
            }
        }
    }
}
