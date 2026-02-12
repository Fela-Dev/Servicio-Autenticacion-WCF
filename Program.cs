using System;

class Program
{
    static void Main()
    {
        var mq = new Conexion.MongoQueries();
        var user = new User { Name = "Ana", Age = 30 };

        // Llama al método genérico: T será User
        var resultado = mq.MongoInsert("users", user);
        Console.WriteLine(resultado);
    }
}