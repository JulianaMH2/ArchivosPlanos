using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== SISTEMA DE GESTION =====");
        string usuarioActivo = Autenticacion.Login();

        if (usuarioActivo == null)
        {
            Console.WriteLine("Acceso denegado. Presione cualquier tecla para salir.");
            Console.ReadKey();
            return;
        }

        int opcion;
        do
        {
            Console.WriteLine("\n===== MENU PRINCIPAL =====");
            Console.WriteLine("1. Agregar persona");
            Console.WriteLine("2. Mostrar personas");
            Console.WriteLine("3. Editar persona");
            Console.WriteLine("4. Eliminar persona");
            Console.WriteLine("5. Informe por ciudad");
            Console.WriteLine("0. Salir");
            Console.Write("Opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opcion invalida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    GestorPersonas.Agregar(usuarioActivo);
                    break;
                case 2:
                    GestorPersonas.Mostrar(usuarioActivo);
                    break;
                case 3:
                    GestorPersonas.Editar(usuarioActivo);
                    break;
                case 4:
                    GestorPersonas.Eliminar(usuarioActivo);
                    break;
                case 5:
                    GestorPersonas.Informe(usuarioActivo);
                    break;
                case 0:
                    Console.WriteLine("Saliendo...");
                    Logger.Registrar(usuarioActivo, "Cerro sesion");
                    break;
                default:
                    Console.WriteLine("Opcion invalida.");
                    break;
            }

        } while (opcion != 0);
    }
}