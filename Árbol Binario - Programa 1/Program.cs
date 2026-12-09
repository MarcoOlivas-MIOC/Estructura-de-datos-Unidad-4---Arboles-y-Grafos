//Program.cs
using ÁrbolBinario;

namespace ÁrbolBinario
{
    internal class Program
    {
        static void Main()
        {
            ArbolBinario arbol = new ArbolBinario();
            int opcion = -1;
            int numero;

            do
            {
                Console.WriteLine("\n======= Menú de Opciones =======");
                Console.WriteLine("1. Insertar");
                Console.WriteLine("2. Buscar");
                Console.WriteLine("3. Eliminar");
                Console.WriteLine("4. Recorrido PreOrden");
                Console.WriteLine("5. Recorrido InOrden");
                Console.WriteLine("6. Recorrido PostOrden");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Entrada inválida. Intente nuevamente.");
                    opcion = -1; // Evita que el bucle termine si opcion quedó en 0 por defecto
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese un número para insertar: ");
                        if (int.TryParse(Console.ReadLine(), out numero))
                            arbol.Insertar(numero);
                        else
                            Console.WriteLine("Entrada inválida.");
                        break;
                    case 2:
                        Console.Write("Ingrese un número para buscar: ");
                        if (int.TryParse(Console.ReadLine(), out numero))
                        {
                            bool encontrado = arbol.Buscar(numero);
                            Console.WriteLine(encontrado ? "Número encontrado." : "Número no encontrado.");
                        }
                        else
                            Console.WriteLine("Entrada inválida.");
                        break;
                    case 3:
                        Console.Write("Ingrese un número para eliminar: ");
                        if (int.TryParse(Console.ReadLine(), out numero))
                            arbol.Eliminar(numero);
                        else
                            Console.WriteLine("Entrada inválida.");
                        break;
                    case 4:
                        Console.WriteLine("Recorrido PreOrden:");
                        arbol.PreOrden(arbol.Raiz);
                        Console.WriteLine();
                        break;
                    case 5:
                        Console.WriteLine("Recorrido InOrden:");
                        arbol.InOrden(arbol.Raiz);
                        Console.WriteLine();
                        break;
                    case 6:
                        Console.WriteLine("Recorrido PostOrden:");
                        arbol.PostOrden(arbol.Raiz);
                        Console.WriteLine();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        break;
                }
            } while (opcion != 0);
        }
    }
}
