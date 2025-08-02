using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examen_CRUZ_MARTINEZ
{
    public class Ciudad
    {
        private static int contador = 1;
        public int Id { get; private set; }
        public string Nombre { get; set; }
        public string Pais { get; set; }
        public int Habitantes { get; set; }
        public double Superficie { get; set; }
        public bool Capital { get; set; }
        public double Densidad => Habitantes / Superficie;

        public Ciudad(string nombre, string pais, int habitantes, double superficie)
        {
            Id = contador++;
            Nombre = nombre;
            Pais = pais;
            Habitantes = habitantes;
            Superficie = superficie;
            Capital = false;
        }

        public string ToCsv() =>
            $"{Id},{Nombre},{Pais},{Habitantes},{Superficie},{Capital},{Densidad:F2}";

        public static Ciudad FromCsv(string linea)
        {
            var datos = linea.Split(',');
            return new Ciudad(datos[1], datos[2], int.Parse(datos[3]), double.Parse(datos[4]))
            {
                Id = int.Parse(datos[0]),
                Capital = bool.Parse(datos[5])
            };
        }
    }
}