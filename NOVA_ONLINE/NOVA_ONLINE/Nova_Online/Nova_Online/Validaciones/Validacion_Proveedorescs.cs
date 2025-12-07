using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nova_Online.Validaciones
{
    public  class Validacion_Proveedorescs
    {
        //validacion de cedula juridica 

        public static bool ValidaCedula(string valor) 
        {
            return !string.IsNullOrEmpty(valor) || valor.Length != 10;
        }// fin validad cedula

        // Nombre proveedor
        public static bool ValidaNombre(string valor)
        {
            return !string.IsNullOrEmpty(valor);
        }// Fin del proveedor

        public static bool ValiddaContado(string valor)
        {
            return !String.IsNullOrEmpty(valor);
        }// fin valida contacto

        //telefono

        public static bool ValidadTelefono(string valor)
        {
            return !string.IsNullOrEmpty(valor) || valor.Length != 8;
        }// fin de valida telefono

        //correo
        public static bool ValidaCorreo(string valor) 
        {
            return !string.IsNullOrEmpty(valor);
        }// fin validad correo

        //estado 

        public static bool ValidaEstado(string valor)
        {
            return valor == "1" || valor == "2";
        }// fin estado
        public static bool ValidaTranssacion(string valor)
        {
            return valor == "1" || valor == "2";
        }// fin estado

        //transacion
    }// fin public class

}// fin de namespace
