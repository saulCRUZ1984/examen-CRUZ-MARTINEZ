using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examen_CRUZ_MARTINEZ
{
    public class Superheroe
    {
        private static int contador = 1;
        public int Id { get; private set; }
        public string Nombre { get; set; }
        public string Poder { get; set; }
        public string Universo { get; set; }
        public string Alias { get; set; }
        public bool Activo { get; set; }
        public int NivelPoder { get; set; }

        public Superheroe(string nombre, string poder, string universo, string alias)
        {
            Id = contador++;
            Nombre = nombre;
            Poder = poder;
            Universo = universo;
            Alias = alias;
            Activo = true;
            NivelPoder = poder.Length * 10;
        }

        public string ToCsv() =>
            $"{Id},{Nombre},{Poder},{Universo},{Alias},{Activo},{NivelPoder}";

        public static Superheroe FromCsv(string linea)
        {
            var datos = linea.Split(',');
            return new Superheroe(datos[1], datos[2], datos[3], datos[4])
            {
                Id = int.Parse(datos[0]),
                Activo = bool.Parse(datos[5]),
                NivelPoder = int.Parse(datos[6])
            };
        }
    }
}