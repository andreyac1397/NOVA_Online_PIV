using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WS_AUTENTICACION.Models
{
    public class Bitacoras
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public System.DateTime Fecha { get; set; }
        public string Metodo { get; set; }
        public string Usuario { get; set; }
        public string Solicitud { get; set; }
        public string Respuesta { get; set; }
        public string Resultado { get; set; }
    }
}