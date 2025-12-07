using System;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.IO;

namespace Nova_Online.Validaciones
{
    public class Simulador_Compras
    {
        private static readonly string AesKeyString = "NovaOnlineAESKey"; // 16 chars
        private static readonly string AesIVString = "NovaOnlineAESIV!"; // 16 chars

        private static readonly byte[] AesKey = Encoding.UTF8.GetBytes(AesKeyString);
        private static readonly byte[] AesIV = Encoding.UTF8.GetBytes(AesIVString);

        public string EnviarCompra(
            string tipoTransaccion,
            string numeroIngreso,
            string fechaCompra,
            string cedulaJuridica,
            string codigoProducto,
            string cantidad,
            string serverIp,
            int serverPort)
        {
            string mensajePlano = $"{tipoTransaccion};{numeroIngreso};{fechaCompra};{cedulaJuridica};{codigoProducto};{cantidad}";
            Console.WriteLine("Mensaje Plano: " + mensajePlano);

            byte[] datosCifrados = EncryptAes(mensajePlano, AesKey, AesIV);

            using (var client = new TcpClient())
            {
                client.Connect(serverIp, serverPort);
                using (NetworkStream stream = client.GetStream())
                {
                    stream.Write(datosCifrados, 0, datosCifrados.Length);

                    byte[] buffer = new byte[1024];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);

                    byte[] respuestaCifrada = new byte[bytesRead];
                    Array.Copy(buffer, respuestaCifrada, bytesRead);

                    return DecryptAes(respuestaCifrada, AesKey, AesIV);
                }
            }
        }

        private byte[] EncryptAes(string plainText, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var msEncrypt = new MemoryStream())
                using (var csEncrypt = new CryptoStream(msEncrypt, aes.CreateEncryptor(), CryptoStreamMode.Write))
                using (var swEncrypt = new StreamWriter(csEncrypt, Encoding.UTF8))
                {
                    swEncrypt.Write(plainText);
                    swEncrypt.Flush();
                    csEncrypt.FlushFinalBlock();
                    return msEncrypt.ToArray();
                }
            }
        }

        private string DecryptAes(byte[] cipherText, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var msDecrypt = new MemoryStream(cipherText))
                using (var csDecrypt = new CryptoStream(msDecrypt, aes.CreateDecryptor(), CryptoStreamMode.Read))
                using (var srDecrypt = new StreamReader(csDecrypt, Encoding.UTF8))
                {
                    return srDecrypt.ReadToEnd();
                }
            }
        }
    }
}
