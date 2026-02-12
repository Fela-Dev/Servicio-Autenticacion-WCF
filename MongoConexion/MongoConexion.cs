using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
namespace Conexion
{

    public class MongoConexion
    {
        private readonly IMongoDatabase _database;
        public MongoConexion()
        {
            // Conexión local a MongoDB
            string connectionString = "mongodb://localhost:27017";
            var client = new MongoClient(connectionString);

            // Nombre de tu base de datos
            _database = client.GetDatabase("db_auntenticador");
        }

        public IMongoDatabase GetDatabase()
        {
            return _database;
        }
        public Boolean TestConnection()
        {
            try
            {
                // Intenta obtener la lista de colecciones para verificar la conexión
                var collections = _database.ListCollections().ToList();
                
                return true; // Conexión exitosa
            }
            catch (Exception)
            {
                return false; // Error en la conexión
            }
        }
    }
}

