using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Conexion;
using WebServices.Entities;
using Tester.ServiceReferenceAun;
namespace Tester
{
    public class Program
    {

        static void Main(string[] args)
        {
            
               

            Console.WriteLine("[Intro]");
                Console.WriteLine("Energy, a heart explosion");
                Console.WriteLine("I need adrenaline");
                Console.WriteLine("Never stop 'til it's in my mind");
                Console.WriteLine("Find your way, adrenaline\n");
                Console.WriteLine("[Chorus]");
                Console.WriteLine("Energy, a heart explosion");
                Console.WriteLine("All I need, adrenaline (Adrenaline)");
                Console.WriteLine("Never stop 'til it's in my mind");
                Console.WriteLine("Find your way, adrenaline\n");

                while (true)
                {
                    Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
                    Console.WriteLine("1 - Prueba Directa con MongoDB");
                    Console.WriteLine("2 - Prueba WebService (pendiente)");
                    Console.WriteLine("0 - Salir");
                    Console.Write("Seleccione una opción: ");
                    string opcion = Console.ReadLine();

                    switch (opcion)
                    {
                        case "1":
                            PruebaDirecta();
                            break;
                        case "2":
                            PruebaWebService();
                            break;
                        case "0":
                            Console.WriteLine("Saliendo del programa...");
                            return;
                        default:
                            Console.WriteLine("Opción no válida. Intente nuevamente.");
                            break;
                    }
                }
            }

            static void PruebaDirecta()
            {
                string mensaje = ":(";

                try
                {
                    // Usuario de prueba
                    SystemUser user = new SystemUser
                    {
                        
                        identificacion = "207890123",
                        nombre = "When the sun goes down kikikiomg",
                        apellido1 = "Soto",
                        apellido2 = "Mora",
                        correo = "felipe@gmail.com",
                        usuario = "gato",
                        contrasena = "gato", // bcrypt hash simulado
                        estado = "activo",
                        tipo = 1
                    };

                    // Conexión a MongoDB
                    Console.WriteLine("Iniciando prueba de conexión a MongoDB...");
                    MongoConexion mongoConexion = new MongoConexion();
                    bool isConnected = mongoConexion.TestConnection();
                    if (isConnected)
                        Console.WriteLine("Conexión a MongoDB exitosa.");
                    else
                    {
                        Console.WriteLine("Error al conectar a MongoDB.");
                        return;
                    }

                    MongoQueries mongoQueries = new MongoQueries();

                    while (true)
                    {
                        Console.WriteLine("\n--- Menú CRUD MongoDB ---");
                        Console.WriteLine("1 - Insertar usuario de prueba");
                        Console.WriteLine("2 - Actualizar usuario");
                        Console.WriteLine("3 - Eliminar usuario");
                        Console.WriteLine("4 - Validar usuario");
                    Console.WriteLine("9 - Volver al menú principal");
                        Console.Write("Seleccione una opción: ");
                        string opcion = Console.ReadLine();

                        switch (opcion)
                        {
                            case "1":
                                Console.WriteLine("Insertando documento de usuario de prueba...");
                                mensaje = mongoQueries.MongoInsert("SystemUser", user);
                                Console.WriteLine("Resultado: " + mensaje);
                                break;

                            case "2":
                                Console.WriteLine("Actualizando usuario...");
                                user.nombre = "Nombre actualizado2";
                                mensaje = mongoQueries.MongoUpdate("SystemUser", user.identificacion, user);
                                Console.WriteLine("Resultado: " + mensaje);
                                break;
                            case "4":
                                Console.WriteLine("Validando usuario...");
                                try
                                {
                                    SystemUser validatedUser = mongoQueries.MongoFindUserByCredentials("gato", "gato");
                                    Console.WriteLine("Usuario validado exitosamente: " + validatedUser.nombre);
                                }
                                catch (ArgumentException argEx)
                                {
                                    Console.WriteLine("Error de validación: " + argEx.Message);
                                }
                                break;
                        case "3":
                                Console.WriteLine("Eliminando usuario...");
                                mensaje = mongoQueries.MongoDelete<SystemUser>("SystemUser", user.identificacion);
                                Console.WriteLine("Resultado: " + mensaje);
                                break;

                            case "9":
                                Console.WriteLine("Regresando al menú principal...");
                                return;

                            default:
                                Console.WriteLine("Opción no válida. Intente nuevamente.");
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ocurrió un error: " + ex.Message);
                }
            }

        static void PruebaWebService()
        {
            Console.WriteLine("Iniciando prueba de conexión a MongoDB...");
            MongoConexion mongoConexion = new MongoConexion();
            bool isConnected = mongoConexion.TestConnection();
            if (isConnected)
                Console.WriteLine("Conexión a MongoDB exitosa.");
            else
            {
                Console.WriteLine("Error al conectar a MongoDB.");
                return;
            }
            ServiceReferenceAun.ServiceAuntenticadorClient auntenticadorSvc = new ServiceReferenceAun.ServiceAuntenticadorClient();
            // XML de ejemplo para insertar usuario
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

            while (true)
            {
                Console.WriteLine("\n--- Prueba con WebService ---");
                Console.WriteLine("1 - Insertar usuario");
                Console.WriteLine("2 - Actualizar usuario");
                Console.WriteLine("3 - Cambiar estado");
                Console.WriteLine("4 - Consultar usuario por credenciales");
                Console.WriteLine("0 - Volver al menú principal");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":

                        using (Tester.ServiceReferenceAun.ServiceAuntenticadorClient client = new Tester.ServiceReferenceAun.ServiceAuntenticadorClient())
                        {
                            var resp = client.ISInsertarUsuario(xmlInsertUser);

                            Console.WriteLine("\n[Insertar usuario vía WebService]");
                            Console.WriteLine("XML enviado:");
                            Console.WriteLine(xmlInsertUser);

                            if (!resp.Resultado)
                            {
                                Console.WriteLine("Error al insertar usuario: " + resp.Mensaje);
                            }
                            else
                            {
                                Console.WriteLine("Usuario insertado correctamente: " + resp.Mensaje);
                            }
                            // Aquí luego iría la llamada real, ej: var resp = client.InsertUser(xmlInsertUser);
                            Console.WriteLine("Simulando envío al servicio..." + resp.Mensaje
                                );
                        }
                        break;

                    case "2":
                        using (Tester.ServiceReferenceAun.ServiceAuntenticadorClient client = new Tester.ServiceReferenceAun.ServiceAuntenticadorClient())
                        {
                            var resp = client.ISUpdateUsuario(xmlInsertUser);

                            Console.WriteLine("\n[Insertar usuario vía WebService]");
                            Console.WriteLine("XML enviado:");
                            Console.WriteLine(xmlInsertUser);

                            if (!resp.Resultado)
                            {
                                Console.WriteLine("Error al insertar usuario: " + resp.Mensaje);
                            }
                            else
                            {
                                Console.WriteLine("Usuario insertado correctamente: " + resp.Mensaje);
                            }
                            // Aquí luego iría la llamada real, ej: var resp = client.InsertUser(xmlInsertUser);
                            Console.WriteLine("Simulando envío al servicio..." + resp.Mensaje
                                );
                        }
                        break;

                    case "3":
                        using (Tester.ServiceReferenceAun.ServiceAuntenticadorClient client = new Tester.ServiceReferenceAun.ServiceAuntenticadorClient())
                        {
                            var resp = client.ISAuntenticarUsuario(xmlInsertUser);

                            Console.WriteLine("\n[Insertar usuario vía WebService]");
                            Console.WriteLine("XML enviado:");
                            Console.WriteLine(xmlInsertUser);

                            if (!resp.Resultado)
                            {
                                Console.WriteLine("Error al insertar usuario: " + resp.Mensaje);
                            }
                            else
                            {
                                Console.WriteLine("Usuario insertado correctamente: " + resp.Mensaje);
                            }
                            // Aquí luego iría la llamada real, ej: var resp = client.InsertUser(xmlInsertUser);
                            Console.WriteLine("Simulando envío al servicio..." + resp.Mensaje
                                );
                        }
                        break;

                    case "4":
                        using (Tester.ServiceReferenceAun.ServiceAuntenticadorClient client = new Tester.ServiceReferenceAun.ServiceAuntenticadorClient())
                        {
                            var resp = client.ISCambiarEstadoUsuario(xmlInsertUser);

                            Console.WriteLine("\n[Insertar usuario vía WebService]");
                            Console.WriteLine("XML enviado:");
                            Console.WriteLine(xmlInsertUser);

                            if (!resp.Resultado)
                            {
                                Console.WriteLine("Error al insertar usuario: " + resp.Mensaje);
                            }
                            else
                            {
                                Console.WriteLine("Usuario insertado correctamente: " + resp.Mensaje);
                            }
                            // Aquí luego iría la llamada real, ej: var resp = client.InsertUser(xmlInsertUser);
                            Console.WriteLine("Simulando envío al servicio..." + resp.Mensaje
                                );
                        }
                        break;

                    case "0":
                        Console.WriteLine("Regresando al menú principal...");
                        return;

                    default:
                        Console.WriteLine("Opción no válida. Intente nuevamente.");
                        break;
                }

                // Pausa antes de volver a mostrar el menú
                Console.WriteLine("\nPresione ENTER para continuar...");
                Console.ReadLine();
            }
        }

    }

}
