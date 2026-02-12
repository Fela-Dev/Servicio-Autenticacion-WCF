using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;


namespace WebServices.Entities
{
    [DataContract]
    public class StandardResponse<T>
    {
        [DataMember]
        public bool Resultado { get; set; }
        [DataMember]
        public string Mensaje { get; set; }
        [DataMember]
        public String idCliente { get; set; }//unicmanete en caso se auntenticar usuario tipo cliente o tipo =2
        [DataMember]
        public int tipoUsuario { get; set; }//unicmanete en caso se auntenticar usuario tipo cliente o tipo =2

        [DataMember]
        public SystemUser usuarioDatos { get; set; }//unicmanete en caso se auntenticar usuario tipo cliente o tipo =2
        [DataMember]
        public List<SystemUser> listaUsuarios { get; set; }//unicmanete en caso se auntenticar usuario tipo cliente o tipo =2
    }
   
}
