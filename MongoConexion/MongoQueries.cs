using EntitiesUtilities;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using WebServices.Entities;
namespace Conexion
{
    public class MongoQueries:MongoConexion
    {

        public string MongoInsert<T>(string collectionName, T document, string id, string user)
        {
            try
            {
                var database = GetDatabase();
                var collection = database.GetCollection<T>(collectionName);

                var builder = Builders<T>.Filter;

                // ---- VALIDACIÓN 1: identificación ----
                if (string.IsNullOrWhiteSpace(id))
                    throw new ArgumentException("El campo 'identificacion' no puede estar vacío.");

                var filterIdentificacion = builder.Eq("identificacion", id);
                var existsIdentificacion = collection.CountDocuments(filterIdentificacion) > 0;

                if (existsIdentificacion)
                    throw new ArgumentException("La identificación ya se encuentra registrada.");

                // ---- VALIDACIÓN 2: usuario ----
                if (!string.IsNullOrWhiteSpace(user))
                {
                    var filterUsuario = builder.Eq("usuario", user);
                    var existsUsuario = collection.CountDocuments(filterUsuario) > 0;

                    if (existsUsuario)
                        throw new ArgumentException("El nombre de usuario ya se encuentra registrado.");
                }

                // ---- Insertar ----
                collection.InsertOne(document);

                return "Insert successful";
            }
            catch (Exception e)
            {
                throw new ArgumentException("Insert failed: " + e.Message);
            }
        }
        public void PreValidaciones<T>(string collectionName, string idNueva, string usuarioNuevo, string oldID)
        {
            XMLHelper xh = new XMLHelper();

            var database = GetDatabase();
            var collection = database.GetCollection<T>(collectionName);

            oldID = oldID.Replace(".", "");
            var objectId = new ObjectId(oldID);

            var builder = Builders<T>.Filter;

            // 🔹 Validar identificación duplicada
            var duplicateIdentificacion = builder.And(
                builder.Eq("identificacion", xh.Cifrar2(idNueva)),
                builder.Ne("_id", objectId)
            );

            bool existeIdentificacion = collection.CountDocuments(duplicateIdentificacion) > 0;

            if (existeIdentificacion)
                throw new ArgumentException("La identificación ya se encuentra pre registrada.");

            // 🔹 Validar usuario duplicado
            var duplicateUsuario = builder.And(
                builder.Eq("usuario", xh.Cifrar2(usuarioNuevo)),
                builder.Ne("_id", objectId)
            );

            bool existeUsuario = collection.CountDocuments(duplicateUsuario) > 0;

            if (existeUsuario)
                throw new ArgumentException("El nombre de usuario ya se encuentra pre registrado.");
        }

        public string MongoUpdate<T>(string collectionName, string id, T updatedDocument,String oldID,String user)
        {
            try
            {
                XMLHelper xh = new XMLHelper();
                var database = GetDatabase();
                var collection = database.GetCollection<T>(collectionName);

                oldID = oldID.Replace(".", "");
                var objectId = new ObjectId(oldID);

                var builder = Builders<T>.Filter;

                // 🔹 1. Verificar si la identificación ya existe en otro documento
                var duplicateFilter = builder.And(
                    builder.Eq("identificacion", id),
                    builder.Ne("_id", objectId)
                );

                var exists = collection.CountDocuments(duplicateFilter) > 0;

                if (exists)
                    throw new ArgumentException("La identificación ya se encuentra registrada.");
                // 🔹 1.1. Verificar si el nombre de usuario existe en otro documento
                var duplicateFilterUsuario = builder.And(
                    builder.Eq("usuario", user),
                    builder.Ne("_id", objectId)
                );

                var existsUsuario = collection.CountDocuments(duplicateFilterUsuario) > 0;

                if (existsUsuario)
                    throw new ArgumentException("El nombre de usuario ya se encuentra registrado.");

                // 🔹 2. Filtro para actualizar solo el documento correcto
                var updateFilter = builder.Eq("_id", objectId);

                // Crear documento BSON
                var updateDoc = updatedDocument.ToBsonDocument();
                updateDoc.Remove("_id");

                // Crear lista de campos a actualizar
                var updates = new List<UpdateDefinition<T>>();
                foreach (var element in updateDoc)
                {
                    updates.Add(Builders<T>.Update.Set(element.Name, element.Value));
                }

                var combinedUpdate = Builders<T>.Update.Combine(updates);

                // 🔹 3. Ejecutar actualización
                var result = collection.UpdateOne(updateFilter, combinedUpdate);

                if (result.ModifiedCount > 0)
                    return "Update successful";
                else
                    return "Se logro";
                    //throw new ArgumentException("Debe cambiar al menos un dato");
            }
            catch (Exception e)
            {
                throw new ArgumentException("Update failed: " + e.Message);
            }

        }

        public String MongoDelete<T>(string collectionName, string id)
        {
            XMLHelper xh = new XMLHelper();
            try
            {
                var database = GetDatabase();
                id = xh.Cifrar2(id);
                var collection = database.GetCollection<T>(collectionName);
                var filter = Builders<T>.Filter.Eq("identificacion", id);
                collection.DeleteOne(filter);
                return "Delete successful";
            }
            catch (Exception e)
            {
                return "Delete failed: " + e.Message;
            }
        }
        public Boolean MongoCambiarEstadoUsuario<T>(string collectionName, string id, string nuevoEstado)
        {
            try
            {
                var database = GetDatabase();
                var collection = database.GetCollection<T>(collectionName);
                var filter = Builders<T>.Filter.Eq("identificacion", id);
                var update = Builders<T>.Update.Set("estado", nuevoEstado);
                var result = collection.UpdateOne(filter, update);

                if (result.MatchedCount == 0)
                {
                    // No se encontró ningún usuario con esa identificación
                    throw new Exception("No existe un usuario con la identificación seleccionada.");
                }
                else if (result.ModifiedCount == 0)
                {
                    // Se encontró el usuario, pero el estado ya tenía el mismo valor
                    throw new Exception("El usuario ya tiene asignado el estado indicado. No se realizaron cambios.");
                }
                else
                {
                    // Actualización exitosa
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar el estado del usuario: {ex.Message}");
            }

        }
        public SystemUser MongoFindUserByCredentials(string username, string password)
        {
            XMLHelper xh = new XMLHelper();
            try
            {
                var database = GetDatabase();
                var collection = database.GetCollection<SystemUser>("SystemUser");

                // Buscar el usuario por nombre de usuario
                var filter = Builders<SystemUser>.Filter.Eq("usuario", xh.Cifrar2(username));
                var user = collection.Find(filter).FirstOrDefault();

                // Si el usuario no existe, lanzar excepción
                if (user == null)
                {
                    throw new ArgumentException("El usuario especificado no existe.");
                    
                }
                if (user.estado != xh.Cifrar2("Activo"))
                {
                    throw new ArgumentException("El usuario se encuentra inactivo.");
                }
                // Verificar contraseña (sin cifrado por ahora)
                if (user.contrasena == xh.Cifrar2(password))
                {
                    return user;
                }
                
                else
                {
                    throw new ArgumentException("Contraseña incorrecta.");
                    //return null; // Contraseña incorrecta
                }
            }
            catch(Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
           
        }
        public SystemUser UsuarioXIdentificacion(string identificacion)
        {
            try
            {
                var database = GetDatabase();
                var collection = database.GetCollection<SystemUser>("SystemUser");

                // Usar lambda para mayor seguridad
                var filter = Builders<SystemUser>.Filter.Eq(u => u.identificacion, identificacion);
                var user = collection.Find(filter).FirstOrDefault();

                if (user == null)
                    throw new ArgumentException("El usuario con la identificación especificada no existe.");

                XMLHelper xh = new XMLHelper();
                var usuarioDescifrado = user;
                
                return usuarioDescifrado ?? user; // :( aiuda
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public List<SystemUser> ListaUsuarios()
        {
            try
            {
                var database = GetDatabase();
                var collection = database.GetCollection<SystemUser>("SystemUser");
                var users = collection.Find(new BsonDocument()).ToList();
                XMLHelper xh = new XMLHelper();
                var usuariosDescifrados = users.Select(user => user).ToList();
                return usuariosDescifrados;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

