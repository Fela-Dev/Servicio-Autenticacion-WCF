using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClienteWS
{
    public class ClientePrueba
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

            using (ClienteWS.ServiceReference1.ServiceAuntenticadorClient ser = new ClienteWS.ServiceReference1.ServiceAuntenticadorClient())
            {
                var resultado = ser.ISInsertarUsuario(xmlInsertUser);
                Console.WriteLine("Resultado de la autenticación: " + resultado);
            }
        }
        public void LlamarServicio2()
        {
            using (ClienteWS.ServiceReference1.ServiceAuntenticadorClient ser = new ClienteWS.ServiceReference1.ServiceAuntenticadorClient())
            {
                var resultado = ser.ISInsertarUsuario(xmlInsertUser);
                Console.WriteLine("Resultado de la autenticación: " + resultado);
            }
        }
    }
}
