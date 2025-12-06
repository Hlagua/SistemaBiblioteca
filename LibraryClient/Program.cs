using System;
using LibraryCore.Services;

class Program
{
    static void Main()
    {
        var service = new LibraryService();

        while (true)
        {
            Console.WriteLine("===== Biblioteca (TDD) =====");
            Console.WriteLine("1. Registrar libro");
            Console.WriteLine("2. Salir");
            Console.Write("Opción: ");
            var opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.Write("Código: ");
                    var code = Console.ReadLine();

                    Console.Write("Título: ");
                    var title = Console.ReadLine();

                    Console.Write("Autor: ");
                    var author = Console.ReadLine();

                    Console.Write("Stock: ");
                    int stock = int.Parse(Console.ReadLine() ?? "0");

                    try
                    {
                        service.RegisterBook(code!, title!, author!, stock);
                        Console.WriteLine("Libro registrado correctamente.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                    break;

                case "2":
                    return;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

            Console.WriteLine();
        }
    }
}
