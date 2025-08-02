using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examen_CRUZ_MARTINEZ
{
    public static class InterfazHelper
    {
        public static void MostrarTitulo(string texto)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(new string('═', texto.Length + 6));
            Console.WriteLine($"║  {texto}  ║");
            Console.WriteLine(new string('═', texto.Length + 6));
            Console.ResetColor();
        }

        public static void MostrarOpcion(string texto, ConsoleColor color = ConsoleColor.Cyan)
        {
            Console.ForegroundColor = color;
            Console.WriteLine($"➡️ {texto}");
            Console.ResetColor();
        }

        public static void MostrarError(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ {mensaje}");
            Console.ResetColor();
        }

        public static void MostrarExito(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✅ {mensaje}");
            Console.ResetColor();
        }
    
  public static void MostrarTabla(List<string[]> filas, string[] encabezados)
        {
            int[] anchos = new int[encabezados.Length];

           
            for (int i = 0; i < encabezados.Length; i++)
            {
                anchos[i] = encabezados[i].Length;
                foreach (var fila in filas)
                    if (fila[i].Length > anchos[i])
                        anchos[i] = fila[i].Length;
            }

            
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("╔");
            for (int i = 0; i < anchos.Length; i++)
            {
                Console.Write(new string('═', anchos[i] + 2));
                Console.Write(i < anchos.Length - 1 ? "╦" : "╗");
            }
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("║");
            for (int i = 0; i < encabezados.Length; i++)
            {
                Console.Write($" {encabezados[i].PadRight(anchos[i])} ║");
            }
            Console.WriteLine();

           
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("╠");
            for (int i = 0; i < anchos.Length; i++)
            {
                Console.Write(new string('═', anchos[i] + 2));
                Console.Write(i < anchos.Length - 1 ? "╬" : "╣");
            }
            Console.WriteLine();

            
            Console.ForegroundColor = ConsoleColor.White;
            foreach (var fila in filas)
            {
                Console.Write("║");
                for (int i = 0; i < fila.Length; i++)
                {
                    Console.Write($" {fila[i].PadRight(anchos[i])} ║");
                }
                Console.WriteLine();
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("╚");
            for (int i = 0; i < anchos.Length; i++)
            {
                Console.Write(new string('═', anchos[i] + 2));
                Console.Write(i < anchos.Length - 1 ? "╩" : "╝");
            }
            Console.WriteLine();
            Console.ResetColor();
        }
    }
}



