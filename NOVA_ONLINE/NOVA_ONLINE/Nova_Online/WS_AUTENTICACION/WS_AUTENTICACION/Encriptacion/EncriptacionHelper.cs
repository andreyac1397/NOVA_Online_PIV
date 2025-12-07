using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace WS_AUTENTICACION.Encriptacion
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
                        {
                            using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                            {
                                swEncrypt.Write(textoPlano);
                            }
                        }
                        return Convert.ToBase64String(msEncrypt.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al encriptar: {ex.Message}");
            }
        }

        public static string Desencriptar(string textoEncriptado)
        {
            try
            {
                if (string.IsNullOrEmpty(textoEncriptado))
                    return textoEncriptado;

                byte[] cipherText = Convert.FromBase64String(textoEncriptado);

                using (Aes aesAlg = Aes.Create())
                {
                    byte[] clave = DerivarClave(ClaveSecreta, 32);

                    aesAlg.Key = clave;
                    aesAlg.IV = IV;
                    aesAlg.Mode = CipherMode.CBC;
                    aesAlg.Padding = PaddingMode.PKCS7;

                    ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                    using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                    {
                        using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                            {
                                return srDecrypt.ReadToEnd();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al desencriptar: {ex.Message}");
            }
        }

        private static byte[] DerivarClave(string claveSecreta, int tamañoBytes)
        {
            using (var derivador = new Rfc2898DeriveBytes(claveSecreta, Salt, 10000))

            {
                return derivador.GetBytes(tamañoBytes);
            }
        }

        public static string ProbarEncriptacion(string textoPrueba)
        {
            try
            {
                string encriptado = Encriptar(textoPrueba);
                string desencriptado = Desencriptar(encriptado);

                return $"Prueba de encriptación:\nTexto original: {textoPrueba}\nTexto encriptado: {encriptado}\nTexto desencriptado: {desencriptado}\nCoinciden: {textoPrueba == desencriptado}";
            }
            catch (Exception ex)
            {
                return $"Error en prueba: {ex.Message}";
            }
        }
    }
}