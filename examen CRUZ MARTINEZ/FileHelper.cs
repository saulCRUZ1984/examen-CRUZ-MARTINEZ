using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace examen_CRUZ_MARTINEZ
{
    public static class FileHelper
    {
        public static List<T> LeerLista<T>(string ruta, Func<string, T> parseador)
        {
            if (!File.Exists(ruta)) return new List<T>();
            return File.ReadAllLines(ruta).Select(parseador).ToList();
        }

        public static void GuardarLista<T>(string ruta, List<T> lista, Func<T, string> formateador)
        {
            File.WriteAllLines(ruta, lista.Select(formateador));
        }
    }
}


