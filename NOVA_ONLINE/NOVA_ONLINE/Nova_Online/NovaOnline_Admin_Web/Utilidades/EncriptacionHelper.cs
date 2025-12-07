using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace NovaOnline_Admin_Web.Utilidades
{
    public static class EncriptacionHelper
    {
        private static readonly string ClaveSecreta = "NovaOnline";
        private static readonly byte[] IV = Encoding.UTF8.GetBytes("1234567890123456");
        private static readonly byte[] Salt = Encoding.UTF8.GetBytes("NovaOnlineDeriv");

        public static string Encriptar(string textoPlano)
        {
            try
            {
                Console.WriteLine($"[ENCRIPTAR] Texto plano recibido: '{textoPlano}'");

                if (string.IsNullOrEmpty(textoPlano))
                    return textoPlano;

                using (Aes aesAlg = Aes.Create())
                {
                    byte[] clave = DerivarClave(ClaveSecreta, 32);

                    aesAlg.Key = clave;
                    aesAlg.IV = IV;
                    aesAlg.Mode = CipherMode.CBC;
                    aesAlg.Padding = PaddingMode.PKCS7;

                    ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                    using (MemoryStream msEncrypt = new MemoryStream())
                    {
                        using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(textoPlano);
                        }

                        string resultado = Convert.ToBase64String(msEncrypt.ToArray());
                        Console.WriteLine($"[ENCRIPTAR] Resultado Base64: '{resultado}'");
                        return resultado;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ENCRIPTAR] ERROR: {ex.Message}");
                throw;
            }
        }

        public static string Desencriptar(string textoEncriptado)
        {
            Console.WriteLine($"[DESENCRIPTAR] Texto recibido: '{textoEncriptado}'");

            try
            {
                if (string.IsNullOrEmpty(textoEncriptado))
                {
                    Console.WriteLine("[DESENCRIPTAR] Cadena vacía -> retorno directo.");
                    return textoEncriptado;
                }

                if (!EsBase64(textoEncriptado))
                {
                    Console.WriteLine("[DESENCRIPTAR] NO es Base64 -> retorno directo.");
                    return textoEncriptado;
                }

                Console.WriteLine("[DESENCRIPTAR] Texto válido Base64. Intentando desencriptar...");

                byte[] buffer = Convert.FromBase64String(textoEncriptado);

                using (Aes aesAlg = Aes.Create())
                {
                    byte[] clave = DerivarClave(ClaveSecreta, 32);

                    aesAlg.Key = clave;
                    aesAlg.IV = IV;
                    aesAlg.Mode = CipherMode.CBC;
                    aesAlg.Padding = PaddingMode.PKCS7;

                    ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                    using (MemoryStream msDecrypt = new MemoryStream(buffer))
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                    {
                        string texto = srDecrypt.ReadToEnd();
                        Console.WriteLine($"[DESENCRIPTAR] Resultado: '{texto}'");
                        return texto;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DESENCRIPTAR] ERROR: {ex.Message}");
                return textoEncriptado;
            }
        }

        private static bool EsBase64(string texto)
        {
            Span<byte> buffer = new Span<byte>(new byte[texto.Length]);
            bool ok = Convert.TryFromBase64String(texto, buffer, out _);
            Console.WriteLine($"[EsBase64] '{texto}' → {ok}");
            return ok;
        }

        private static byte[] DerivarClave(string claveSecreta, int tamañoBytes)
        {
            return new Rfc2898DeriveBytes(claveSecreta, Salt, 10000).GetBytes(tamañoBytes);
        }
    }
}
