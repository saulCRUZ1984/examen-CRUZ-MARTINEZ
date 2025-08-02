using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examen_CRUZ_MARTINEZ
{

    class Program
    {
        static List<Superheroe> heroes = new List<Superheroe>();
        static List<Ciudad> ciudades = new List<Ciudad>();

        static void Main()
        {
           
            heroes = FileHelper.LeerLista("heroes.txt", Superheroe.FromCsv);
            ciudades = FileHelper.LeerLista("ciudades.txt", Ciudad.FromCsv);

            Menu();

            
            FileHelper.GuardarLista("heroes.txt", heroes, h => h.ToCsv());
            FileHelper.GuardarLista("ciudades.txt", ciudades, c => c.ToCsv());

          
        }

        static void Menu()
        {
            int opcion;
            do
            {
                Console.Clear();
                InterfazHelper.MostrarTitulo(" Sistema de Gestión de Superheroes y Ciudades");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔════════════════════════════════════════════╗");
                Console.WriteLine("║  1. Crear Superheroe                       ║");
                Console.WriteLine("║  2. Listar Superheroes                     ║");
                Console.WriteLine("║  3. Buscar Superheroe por Id               ║");
                Console.WriteLine("║  4. Modificar Superheroe                   ║");
                Console.WriteLine("║  5. Eliminar Superheroe                    ║");
                Console.WriteLine("║  6. Crear Ciudad                           ║");
                Console.WriteLine("║  7. Listar Ciudades                        ║");
                Console.WriteLine("║  8. Buscar Ciudad por Id                   ║");
                Console.WriteLine("║  9. Modificar Ciudad                       ║");
                Console.WriteLine("║ 10. Eliminar Ciudad                        ║");
                Console.WriteLine("║ 11. Salir                                  ║");
                Console.WriteLine("║ 12. Ver archivos exportados                ║");
                Console.WriteLine("╚════════════════════════════════════════════╝");
                Console.ResetColor();


                Console.Write("\nElige una opción: ");
                if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = -1;

                Console.WriteLine();
                switch (opcion)
                {
                    case 1: AgregarSuperheroe(); break;
                    case 2: ListarHeroes(); break;
                    case 3: ConsultarPorId(); break;
                    case 4: ActualizarSuperheroe(); break;
                    case 5: EliminarSuperheroe(); break;
                    case 6: AgregarCiudad(); break;
                    case 7: ListarCiudades(); break;
                    case 8: BuscarCiudadPorId(); break;
                    case 9: ActualizarCiudad(); break;
                    case 10: EliminarCiudad(); break;
                    case 11: Console.WriteLine("👋 Saliendo..."); break;
                    case 12: AbrirArchivo("heroes.txt"); AbrirArchivo("ciudades.txt"); break;
                    default: InterfazHelper.MostrarError("Opción inválida."); break;
                }

                Console.WriteLine("\nPresiona una tecla para continuar...");
                Console.ReadKey();

            } while (opcion != 11);
        }


        static void AgregarSuperheroe()
        {
            Console.Clear();
            InterfazHelper.MostrarTitulo("Agregar Superheroe");

            Console.Write("Nombre: "); string nombre = Console.ReadLine();
            Console.Write("Poder: "); string poder = Console.ReadLine();
            Console.Write("Universo: "); string universo = Console.ReadLine();
            Console.Write("Alias: "); string alias = Console.ReadLine();

            var nuevo = new Superheroe(nombre, poder, universo, alias);
            heroes.Add(nuevo);

            InterfazHelper.MostrarExito($"Superheroe agregado. ID: {nuevo.Id}");
        }

        static void AgregarCiudad()
        {
            Console.Clear();
            InterfazHelper.MostrarTitulo("Agregar Ciudad");

            Console.Write("Nombre: "); string nombre = Console.ReadLine();
            Console.Write("País: "); string pais = Console.ReadLine();
            Console.Write("Habitantes: "); int habitantes = int.Parse(Console.ReadLine());
            Console.Write("Superficie: "); double superficie = double.Parse(Console.ReadLine());

            var nueva = new Ciudad(nombre, pais, habitantes, superficie);
            ciudades.Add(nueva);

            InterfazHelper.MostrarExito($"Ciudad agregada. ID: {nueva.Id}");
        }

        static void ListarHeroes()
        {
            Console.Clear();
            InterfazHelper.MostrarTitulo("Lista de Superheroes");

            var encabezados = new[] { "ID", "Nombre", "Poder", "Universo", "Nivel" };
            var filas = heroes.Select(h => new[]
            {
            h.Id.ToString(),
            h.Nombre,
            h.Poder,
            h.Universo,
            h.NivelPoder.ToString()
        }).ToList();

            InterfazHelper.MostrarTabla(filas, encabezados);
        }

        static void ListarCiudades()
        {
            Console.Clear();
            InterfazHelper.MostrarTitulo("Lista de Ciudades");

            var encabezados = new[] { "ID", "Nombre", "País", "Habitantes", "Superficie", "Capital", "Densidad" };
            var filas = ciudades.Select(c => new[]
            {
            c.Id.ToString(),
            c.Nombre,
            c.Pais,
            c.Habitantes.ToString(),
            c.Superficie.ToString("F2"),
            c.Capital ? "Sí" : "No",
            c.Densidad.ToString("F2")
        }).ToList();

            InterfazHelper.MostrarTabla(filas, encabezados);
        }
        static void BuscarCiudadPorId()
        {
            Console.Write("Ingresa el ID de la ciudad: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                InterfazHelper.MostrarError("ID inválido.");
                return;
            }

            var ciudad = ciudades.FirstOrDefault(c => c.Id == id);
            if (ciudad == null)
            {
                InterfazHelper.MostrarError("Ciudad no encontrada.");
            }
            else
            {
                var fila = new List<string[]> { new string[] { ciudad.Id.ToString(), ciudad.Nombre } };
                string[] encabezado = { "ID", "Nombre" };
                InterfazHelper.MostrarTabla(fila, encabezado);
            }
        }


        static void ConsultarPorId()
        {
            Console.Clear();
            Console.Write("ID a consultar: ");
            int id = int.Parse(Console.ReadLine());

            var h = heroes.Find(x => x.Id == id);
            if (h != null)
            {
                InterfazHelper.MostrarTitulo("Superheroe encontrado");
                InterfazHelper.MostrarTabla(new List<string[]> {
                new[] { h.Id.ToString(), h.Nombre, h.Poder, h.Universo, h.NivelPoder.ToString() }
            }, new[] { "ID", "Nombre", "Poder", "Universo", "Nivel" });
                return;
            }

            var c = ciudades.Find(x => x.Id == id);
            if (c != null)
            {
                InterfazHelper.MostrarTitulo("Ciudad encontrada");
                InterfazHelper.MostrarTabla(new List<string[]> {
                new[] { c.Id.ToString(), c.Nombre, c.Pais, c.Habitantes.ToString(), c.Superficie.ToString("F2"), c.Capital ? "Sí" : "No", c.Densidad.ToString("F2") }
            }, new[] { "ID", "Nombre", "País", "Habitantes", "Superficie", "Capital", "Densidad" });
            }
            else
            {
                InterfazHelper.MostrarError("No se encontró ningún registro con ese ID.");
            }
        }

        static void EliminarSuperheroe()
        {
            Console.Clear();
            Console.Write("ID del Superheroe a eliminar: ");
            int id = int.Parse(Console.ReadLine());
            int eliminado = heroes.RemoveAll(h => h.Id == id);
            InterfazHelper.MostrarExito(eliminado > 0 ? "Superheroe eliminado." : "No encontrado.");
        }

        static void EliminarCiudad()
        {
            Console.Clear();
            Console.Write("ID de la Ciudad a eliminar: ");
            int id = int.Parse(Console.ReadLine());
            int eliminado = ciudades.RemoveAll(c => c.Id == id);
            InterfazHelper.MostrarExito(eliminado > 0 ? "Ciudad eliminada." : "No encontrada.");
        }

        static void ActualizarSuperheroe()
        {
            Console.Clear();
            Console.Write("ID del Superheroe a actualizar: ");
            int id = int.Parse(Console.ReadLine());
            var h = heroes.Find(x => x.Id == id);
            if (h != null)
            {
                Console.Write("Nuevo Nombre: "); h.Nombre = Console.ReadLine();
                Console.Write("Nuevo Poder: "); h.Poder = Console.ReadLine();
                Console.Write("Nuevo Universo: "); h.Universo = Console.ReadLine();
                Console.Write("Nuevo Alias: "); h.Alias = Console.ReadLine();
                InterfazHelper.MostrarExito("Superheroe actualizado.");
            }
            else InterfazHelper.MostrarError("No encontrado.");
        }

        static void ActualizarCiudad()
        {
            Console.Clear();
            Console.Write("ID de la Ciudad a actualizar: ");
            int id = int.Parse(Console.ReadLine());
            var c = ciudades.Find(x => x.Id == id);
            if (c != null)
            {
                Console.Write("Nuevo Nombre: "); c.Nombre = Console.ReadLine();
                Console.Write("Nuevo País: "); c.Pais = Console.ReadLine();
                Console.Write("Nuevo número de Habitantes: "); c.Habitantes = int.Parse(Console.ReadLine());
                Console.Write("Nueva Superficie (km²): "); c.Superficie = double.Parse(Console.ReadLine());
                Console.Write("¿Es capital? (true/false): "); c.Capital = bool.Parse(Console.ReadLine());
                InterfazHelper.MostrarExito("Ciudad actualizada.");
            }
            else InterfazHelper.MostrarError("No encontrada.");
        }
        static void AbrirArchivo(string ruta)
        {
            try
            {
                var proceso = new System.Diagnostics.Process();
                proceso.StartInfo.FileName = ruta;
                proceso.StartInfo.UseShellExecute = true;
                proceso.Start();
            }
            catch (Exception ex)
            {
                InterfazHelper.MostrarError($"No se pudo abrir el archivo: {ex.Message}");
            }
        }

    }
}