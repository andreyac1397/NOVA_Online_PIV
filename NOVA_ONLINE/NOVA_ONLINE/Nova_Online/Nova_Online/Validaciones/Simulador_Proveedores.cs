using System;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.IO;

namespace Nova_Online.Validaciones
{
    public class Simulador_Proveedores
    {
        private static readonly string AesKeyString = "NovaOnlineAESKey";
        private static readonly string AesIVString = "NovaOnlineAESIV!";

        private static readonly byte[] AesKey = Encoding.UTF8.GetBytes(AesKeyString);
        private static readonly byte[] AesIV = Encoding.UTF8.GetBytes(AesIVString);

        // telefono ahora es string
        public string EnviarMovimiento(string cedulaJuridica, string nombre, string contacto, string telefono, string correo, string estado, int transaccion, string serverIp, int serverPort)
        {
            // Normalizar entradas
            cedulaJuridica = cedulaJuridica?.Trim();
            nombre = nombre?.Trim();
            contacto = contacto?.Trim();
            telefono = telefono?.Trim();
            correo = correo?.Trim();
            estado = estado?.Trim();

            // Construir mensaje plano con ";" como separador
            string Mensaje_Plano = $"{cedulaJuridica};{nombre};{contacto};{telefono};{correo};{estado};{transaccion}";
            Console.WriteLine("Mensaje Plano: " + Mensaje_Plano);

            byte[] datosCifrados;
            try
            {
                datosCifrados = EncryptAes(Mensaje_Plano, AesKey, AesIV);
            }
            catch (Exception ex)
            {
                return $"Error de cifrado: {ex.Message}";
            }

            using (var client = new TcpClient())
            {
                try
                {
                    client.Connect(serverIp, serverPort);
                    using (NetworkStream stream = client.GetStream())
                    {
                        stream.Write(datosCifrados, 0, datosCifrados.Length);

                        byte[] buffer = new byte[1024]; // Ajustar según tamaño esperado
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);

                        byte[] respuestaCifrada = new byte[bytesRead];
                        Array.Copy(buffer, respuestaCifrada, bytesRead);

                        string respuestaPlano = DecryptAes(respuestaCifrada, AesKey, AesIV);
                        return respuestaPlano;
                    }
                }
                catch (SocketException ex)
                {
                    return $"ERROR DE CONEXION: {ex.Message}";
                }
                catch (Exception ex)
                {
                    return $"ERROR DE DESCIFRADO: {ex.Message}";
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
                using (var swEncrypt = new StreamWriter(csEncrypt, new UTF8Encoding(false))) // <- evita BOM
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
                    string result = srDecrypt.ReadToEnd();
                    // Quitar BOM si existe al inicio
                    if (!string.IsNullOrEmpty(result) && result[0] == '\uFEFF')
                        result = result.Substring(1);
                    return result;
                }
            }
        }
    }
}
