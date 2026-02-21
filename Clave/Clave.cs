using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clave
{
    internal class Clave
    {
        public string Nombre { get; set;}
        public string Apellido { get; set;}
        public string Dia {  get; set;}
        public string Mes {  get; set;}
        public string Año { get; set;}
        public string GenerarClave()
        {
            string parteNombre = Nombre.Length >= 2 ? Nombre.Substring(0, 2) : Nombre;
            string parteApellido = Apellido.Length >= 2 ? Apellido.Substring(Apellido.Length - 2, 2) : Apellido;
            string parteDia=Dia.PadLeft(2,'0');
            string parteMes = Mes.PadLeft(2, '0');
            string parteAño = Año.Length >= 2 ? Año.Substring(Año.Length - 2, 2) : Año;
            return parteNombre + parteApellido + parteDia + parteMes + parteAño;
        }
    }
}
