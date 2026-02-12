
using Conexion;
using EntitiesUtilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.ServiceModel.Channels;
using System.Web.Hosting;
using WebServices.Entities;


// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.
public class ServiceAuntenticador : IServiceAuntenticador
{
    private readonly BitacoraService _bitacora;

    public ServiceAuntenticador()
    {
        _bitacora = new BitacoraService();
    }

    public StandardResponse<String> ConsultaUsuario(String xml)
    {
        var solicitud = new { Operacion = "ConsultaUsuario", XML = xml };
        try
        {
            SystemUser usuario2;
            XMLHelper xh = new XMLHelper();
            MongoQueries mongoQueries = new MongoQueries();

            SystemUser usuario = xh.DeserializeFromXml<SystemUser>(xml);
            usuario2 = mongoQueries.UsuarioXIdentificacion(xh.Cifrar2(usuario.identificacion));

            var respuesta = new StandardResponse<String>
            {
                Resultado = true,
                usuarioDatos = usuario2,
                Mensaje = "Usuario consultado correctamente."
            };

            // REGISTRAR EN BITÁCORA
            _bitacora.Registrar(solicitud, respuesta);
            return respuesta;
        }
        catch (Exception ex)
        {
            var respuestaError = new StandardResponse<String>
            {
                Resultado = false,
                Mensaje = "Error al consultar usuario: " + ex.Message
            };

            // REGISTRAR ERROR EN BITÁCORA
            _bitacora.Registrar(solicitud, respuestaError, ex);
            return respuestaError;
        }
    }
    public StandardResponse<String> ISValidacionesUsuario(string XMLDatosUsuario,String oldId)
    {
        MongoQueries mongoQueries = new MongoQueries();
        var solicitud = new { Operacion = "ISValidacionesUsuario", XML = XMLDatosUsuario };
        try
        {
            XMLHelper xh = new XMLHelper();
            SystemUser user = xh.DeserializeFromXml<SystemUser>(XMLDatosUsuario);
            user.Validar();
            mongoQueries.PreValidaciones<SystemUser>("SystemUser", user.identificacion,  user.usuario, oldId);



            var respuesta = new StandardResponse<String>
            {
                Resultado = true,
                Mensaje = "Usuario vallidado correctamente."
            };

            // REGISTRAR EN BITÁCORA
            _bitacora.Registrar(solicitud, respuesta);
            return respuesta;
        }
        catch (Exception ex)
        {
            var respuestaError = new StandardResponse<String>
            {
                Resultado = false,
                Mensaje = "Error con los siguientes datos del usuario: " + ex.Message
            };

            // REGISTRAR ERROR EN BITÁCORA
            _bitacora.Registrar(solicitud, respuestaError, ex);
            return respuestaError;
        }

    }
    public StandardResponse<String> ISInsertarUsuario(string XMLDatosUsuario)
    {
        var solicitud = new { Operacion = "ISInsertarUsuario", XML = XMLDatosUsuario };
        try
        {
            XMLHelper xh = new XMLHelper();
            SystemUser user = xh.DeserializeFromXml<SystemUser>(XMLDatosUsuario);
            user.Validar();

            MongoQueries mongoQueries = new MongoQueries();
            user = xh.CifrarUsuario(user);
            string resultado = mongoQueries.MongoInsert("SystemUser", user,user.identificacion,user.usuario);

            var respuesta = new StandardResponse<String>
            {
                Resultado = true,
                Mensaje = "Usuario insertado correctamente."
            };

            // REGISTRAR EN BITÁCORA
            _bitacora.Registrar(solicitud, respuesta);
            return respuesta;
        }
        catch (Exception ex)
        {
            var respuestaError = new StandardResponse<String>
            {
                Resultado = false,
                Mensaje = "Error al insertar usuario: " + ex.Message
            };

            // REGISTRAR ERROR EN BITÁCORA
            _bitacora.Registrar(solicitud, respuestaError, ex);
            return respuestaError;
        }
    }

    public StandardResponse<String> ISUpdateUsuario(String XMLDAtosUsuario, String oldId)
    {
        var solicitud = new { Operacion = "ISUpdateUsuario", XML = XMLDAtosUsuario, OldId = oldId };
        try
        {
            XMLHelper xh = new XMLHelper();
            SystemUser user = xh.DeserializeFromXml<SystemUser>(XMLDAtosUsuario);
            user.Validar();

            MongoQueries mongoQueries = new MongoQueries();
            user = xh.CifrarUsuario(user);
            String resultado = mongoQueries.MongoUpdate<SystemUser>("SystemUser", user.identificacion, user, oldId,user.usuario);

            var respuesta = new StandardResponse<String>
            {
                Resultado = true,
                Mensaje = "Usuario actualizado correctamente."
            };

            // REGISTRAR EN BITÁCORA
            _bitacora.Registrar(solicitud, respuesta);
            return respuesta;
        }
        catch (Exception ex)
        {
            var respuestaError = new StandardResponse<String>
            {
                Resultado = false,
                Mensaje = "Error al actualizar usuario: " + ex.Message
            };

            // REGISTRAR ERROR EN BITÁCORA
            _bitacora.Registrar(solicitud, respuestaError, ex);
            return respuestaError;
        }
    }
    public StandardResponse<String> ISCambiarEstadoUsuario(String XMLDAtosUsuario)
    {
        var solicitud = new { Operacion = "ISCambiarEstadoUsuario", XML = XMLDAtosUsuario };
        try
        {
            XMLHelper xh = new XMLHelper();
            SystemUser user = xh.DeserializeFromXml<SystemUser>(XMLDAtosUsuario);

            MongoQueries mongoQueries = new MongoQueries();
            user = xh.CifrarUsuario(user);
            Boolean resultado = mongoQueries.MongoCambiarEstadoUsuario<SystemUser>("SystemUser", user.identificacion, (user.estado));

            var respuesta = new StandardResponse<String>
            {
                Resultado = true,
                Mensaje = "Estado del usuario cambiado correctamente."
            };

            // REGISTRAR EN BITÁCORA
            _bitacora.Registrar(solicitud, respuesta);
            return respuesta;
        }
        catch (Exception ex)
        {
            var respuestaError = new StandardResponse<String>
            {
                Resultado = false,
                Mensaje = "Error al cambiar estado del usuario: " + ex.Message
            };

            // REGISTRAR ERROR EN BITÁCORA
            _bitacora.Registrar(solicitud, respuestaError, ex);
            return respuestaError;
        }

    }
    public StandardResponse<String> ISAuntenticarUsuario(String XMLDAtosUsuario)
    {
        var solicitud = new { Operacion = "ISAuntenticarUsuario", XML = XMLDAtosUsuario };
        try
        {
            XMLHelper xh = new XMLHelper();
            SystemUser user = xh.DeserializeFromXml<SystemUser>(XMLDAtosUsuario);

            MongoQueries mongoQueries = new MongoQueries();
            SystemUser usuarioEncontrado = mongoQueries.MongoFindUserByCredentials(user.usuario, user.contrasena);

            StandardResponse<String> respuesta;
            if (usuarioEncontrado.tipo == "2")
            {
                respuesta = new StandardResponse<String>
                {
                    Resultado = true,
                    Mensaje = "Usuario autenticado correctamente.",
                    idCliente = usuarioEncontrado.tipo
                };
            }
            else
            {
                respuesta = new StandardResponse<String>
                {
                    Resultado = true,
                    Mensaje = "Usuario autenticado correctamente.",
                    idCliente = xh.Descifrar2(usuarioEncontrado.tipo),
                    usuarioDatos = usuarioEncontrado    
                };
            }

            // REGISTRAR EN BITÁCORA
            _bitacora.Registrar(solicitud, respuesta);
            return respuesta;
        }
        catch (Exception ex)
        {
            var respuestaError = new StandardResponse<String>
            {
                Resultado = false,
                Mensaje = "Error al autenticar usuario: " + ex.Message
            };

            // REGISTRAR ERROR EN BITÁCORA
            _bitacora.Registrar(solicitud, respuestaError, ex);
            return respuestaError;
        }
    }
    public StandardResponse<String> ISListaUsuarios()
    {
        var solicitud = new { Operacion = "ISListaUsuarios" };
        try
        {
            MongoQueries mongoQueries = new MongoQueries();
            List<SystemUser> listaUsuarios = mongoQueries.ListaUsuarios();
            var respuesta = new StandardResponse<String>
            {
                Resultado = true,
                Mensaje = "Lista de usuarios obtenida correctamente.",
                listaUsuarios = listaUsuarios
            };
            // REGISTRAR EN BITÁCORA
            _bitacora.Registrar(solicitud, respuesta);
            return respuesta;
        }
        catch (Exception ex)
        {
            var respuestaError = new StandardResponse<String>
            {
                Resultado = false,
                Mensaje = "Error al obtener la lista de usuarios: " + ex.Message
            };
            // REGISTRAR ERROR EN BITÁCORA
            _bitacora.Registrar(solicitud, respuestaError, ex);
            return respuestaError;
        }
    }
    public  StandardResponse<String> ISEliminarUsuario(String id)
    {
        MongoQueries mongoQueries = new MongoQueries();
        String respuesta;
        try
        {
            respuesta = mongoQueries.MongoDelete<SystemUser>("SystemUser", id);

            //var standardResponse = new StandardResponse<String>();

            var standardResponse = new StandardResponse<String>
            {
                Resultado = true,
                Mensaje = respuesta
            };
            return standardResponse;
        }
        catch (Exception ex)
        {
            var standardResponse = new StandardResponse<String>
            {
                Resultado = false,
                Mensaje = "Error al eliminar usuario: " + ex.Message
            };
            return standardResponse;
        }

    }


}
