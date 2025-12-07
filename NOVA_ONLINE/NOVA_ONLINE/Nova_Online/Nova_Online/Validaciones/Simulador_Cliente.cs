using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.IO;


namespace Nova_Online.Validaciones
{
    public  class Simulador_Cliente
    {
        private static readonly string AesKeyString = "NovaOnlineAESKey"; // Clave de 16 caracteres para AES-128
        private static readonly string AesIVString = "NovaOnlineAESIV!"; // IV de 16 caracteres

        private static readonly byte[] AesKey = Encoding.UTF8.GetBytes(AesKeyString);
        private static readonly byte[] AesIV = Encoding.UTF8.GetBytes(AesIVString);

        public string EnviarMovimiento(string NumeroProducto, int Precio, string TipoMovimiento, string Nombre, string serverIp, int serverPort)
        { 
            string mensajePlano =$"{NumeroProducto};{Precio};{TipoMovimiento};{Nombre}";
            Console.WriteLine("Mensaje plano: " + mensajePlano);

            //cifrar el mensaje
            byte[] datosCifrados;
            try 
            {
                datosCifrados = EncryptAes(mensajePlano,AesKey, AesIV);

            }//fin del try

            catch (Exception ex)
            {
                return $"ERROR DE CIFRADO: {ex.Message}";
            }// fin del catch

            //Conexion por socket 

            using (var Client = new TcpClient())
            {
                try 
                {
                    Client.Connect(serverIp, serverPort);

                    using (NetworkStream stream = Client.GetStream())
                    {
                        stream.Write(datosCifrados,0,datosCifrados.Length);
                        byte[] buffer = new byte[Client.ReceiveBufferSize];
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);

                        byte[] respuestaCifrada = new byte[bytesRead];
                        Array.Copy(buffer,  respuestaCifrada,  bytesRead);

                        string respuestaPlano = DecryptAes(respuestaCifrada, AesKey, AesIV);
                        return respuestaPlano;
                    }// fin using
                
                }//fin del try

                catch (SocketException ex)
                {
                    return $"ERROR DE CONEXIÓN: {ex.Message}";
                }// fin del catch
                catch(Exception ex)
                {
                    return $"ERROR DE DESCIFRADO: {ex.Message}";
                }// fin del catch

            }//fin del using

        }// fin de    enviarMovimiento

        private byte[] EncryptAes(string plainText, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using(var msEncrypt= new System.IO.MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (var swEncrypt = new System.IO.StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(plainText);
                        }
                        return msEncrypt.ToArray();
                    }
                }
            }
        }// fin del metodo EncryptAes

        private string DecryptAes(byte[] cipherText, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (var msDecrypt = new System.IO.MemoryStream(cipherText))
                {
                    using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (var srDecrypt = new System.IO.StreamReader(csDecrypt))
                        {
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }// fin del metodo DecryptAes

    }// fin del public class
}
