using System;
using MongoDB.Driver;
using WS_AUTENTICACION.Models;

namespace WS_AUTENTICACION.Data
{
    public class MongoConnect
    {
        private readonly IMongoDatabase _database;
        private const string DbName = "WS_AUTENTICACION";
        private const string CollUsuarios = "Usuarios";

        public MongoConnect()
        {
            var connectionString = "mongodb://localhost:27017";
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase("WS_AUTENTICACION");

            CrearIndices();
        }



        public IMongoCollection<Usuarios> Usuarios =>
            _database.GetCollection<Usuarios>(CollUsuarios);

        private void CrearIndices()
        {
            try
            {
                // Único por Usuario (valor ENCRIPTADO)
                var ixUsuario = new CreateIndexModel<Usuarios>(
                    Builders<Usuarios>.IndexKeys.Ascending(u => u.Usuario),
                    new CreateIndexOptions { Unique = true, Name = "UX_Usuarios_Usuario" }
                );
                Usuarios.Indexes.CreateOne(ixUsuario);

                // Único por Identificacion
                var ixIdentificacion = new CreateIndexModel<Usuarios>(
                    Builders<Usuarios>.IndexKeys.Ascending(u => u.Identificacion),
                    new CreateIndexOptions { Unique = true, Name = "UX_Usuarios_Identificacion" }
                );
                Usuarios.Indexes.CreateOne(ixIdentificacion);

                // Compuesto para acelerar AutenticarUsuario: Usuario + Tipo + Estado
                var ixLogin = new CreateIndexModel<Usuarios>(
                    Builders<Usuarios>.IndexKeys
                        .Ascending(u => u.Usuario)
                        .Ascending(u => u.Tipo)
                        .Ascending(u => u.Estado),
                    new CreateIndexOptions { Unique = false, Name = "IX_Usuarios_Login" }
                );
                Usuarios.Indexes.CreateOne(ixLogin);
            }
            catch (MongoCommandException mce)
            {
                // Si los índices ya existen u otra notificación de comando
                System.Diagnostics.Debug.WriteLine($"Index creation notice: {mce.Message}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating indexes: {ex.Message}");
            }
        }
    }
}
