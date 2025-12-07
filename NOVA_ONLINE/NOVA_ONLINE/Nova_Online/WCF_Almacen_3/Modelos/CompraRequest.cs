using System.Runtime.Serialization;

[DataContract]
public class CompraRequest
{
    [DataMember(Order = 1)] public string NumeroIngreso { get; set; }
    [DataMember(Order = 2)] public string FechaCompra { get; set; } // yyyyMMdd
    [DataMember(Order = 3)] public string CedulaJuridica { get; set; }
    [DataMember(Order = 4)] public string CodigoProducto { get; set; }
    [DataMember(Order = 5)] public int Cantidad { get; set; }
}

[DataContract]
public class StandardResponse
{
    [DataMember(Order = 1)] public bool Resultado { get; set; }
    [DataMember(Order = 2)] public string Mensaje { get; set; }
    [DataMember(Order = 3)] public string FechaRespuesta { get; set; }
}
