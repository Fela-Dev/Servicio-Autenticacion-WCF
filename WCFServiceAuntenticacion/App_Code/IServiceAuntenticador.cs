
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using WebServices.Entities;

// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IService1" en el código y en el archivo de configuración a la vez.
[ServiceContract]
public interface IServiceAuntenticador
{
    [OperationContract]
    StandardResponse<String> ISInsertarUsuario(String XMLDAtosUsuario);

    [OperationContract]
    StandardResponse<String> ISUpdateUsuario(String XMLDAtosUsuario,String oldId);

    [OperationContract]
    StandardResponse<String> ISCambiarEstadoUsuario(String XMLDAtosUsuario);

    [OperationContract]
    StandardResponse<String> ISAuntenticarUsuario(String XMLDAtosUsuario);
    [OperationContract]
    StandardResponse<String> ConsultaUsuario(String identificacion);
    [OperationContract]
    StandardResponse<String> ISListaUsuarios();


    //ISEliminarUsuario

    [OperationContract]
    StandardResponse<String> ISEliminarUsuario(String id);

    [OperationContract]
    StandardResponse<String> ISValidacionesUsuario(string XMLDatosUsuario, String oldId);

    //Validaciones
    // TODO: agregue aquí sus operaciones de servicio
}

// Utilice un contrato de datos, como se ilustra en el ejemplo siguiente, para agregar tipos compuestos a las operaciones de servicio.


