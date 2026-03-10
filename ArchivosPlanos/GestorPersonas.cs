using System;
using System.Collections.Generic;
using System.IO;

class GestorPersonas
{
    private static string archivo = "personas.txt";

    public static List<Persona> LeerPersonas()
    {
        List<Persona> lista = new List<Persona>();
        if (!File.Exists(archivo)) return lista;

        string[] lineas = File.ReadAllLines(archivo);
        foreach (string linea in lineas)
        {
            string[] p = linea.Split(',');
            if (p.Length < 6) continue;
            lista.Add(new Persona(int.Parse(p[0]), p[1], p[2], p[3], p[4], double.Parse(p[5])));
        }
        return lista;
    }

    public static void GuardarPersonas(List<Persona> lista)
    {
        List<string> lineas = new List<string>();
        foreach (var p in lista)
            lineas.Add(p.ToString());
        File.WriteAllLines(archivo, lineas);
    }

    public static void Agregar(string usuarioActivo)
    {
        List<Persona> lista = LeerPersonas();

        int id;
        while (true)
        {
            Console.Write("ID (numero unico): ");
            string idStr = Console.ReadLine();
            if (!int.TryParse(idStr, out id)) { Console.WriteLine("El ID debe ser un numero."); continue; }
            if (lista.Exists(p => p.Id == id)) { Console.WriteLine("El ID ya existe."); continue; }
            break;
        }

        string nombres;
        while (true)
        {
            Console.Write("Nombres: ");
            nombres = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nombres)) { Console.WriteLine("El nombre no puede estar vacio."); continue; }
            break;
        }

        string apellidos;
        while (true)
        {
            Console.Write("Apellidos: ");
            apellidos = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(apellidos)) { Console.WriteLine("Los apellidos no pueden estar vacios."); continue; }
            break;
        }

        string telefono;
        while (true)
        {
            Console.Write("Telefono: ");
            telefono = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(telefono) || telefono.Length < 7) { Console.WriteLine("Telefono invalido."); continue; }
            break;
        }

        Console.Write("Ciudad: ");
        string ciudad = Console.ReadLine();

        double balance;
        while (true)
        {
            Console.Write("Balance: ");
            string balStr = Console.ReadLine();
            if (!double.TryParse(balStr, out balance) || balance < 0) { Console.WriteLine("El balance debe ser un numero positivo."); continue; }
            break;
        }

        lista.Add(new Persona(id, nombres, apellidos, telefono, ciudad, balance));
        GuardarPersonas(lista);
        Logger.Registrar(usuarioActivo, "Agrego persona con ID: " + id);
        Console.WriteLine("Persona agregada correctamente.");
    }

    public static void Mostrar(string usuarioActivo)
    {
        List<Persona> lista = LeerPersonas();
        if (lista.Count == 0) { Console.WriteLine("No hay personas registradas."); return; }

        Console.WriteLine("\n{0,-5} {1,-15} {2,-15} {3,-12} {4,-12} {5,10}", "ID", "Nombres", "Apellidos", "Telefono", "Ciudad", "Balance");
        Console.WriteLine(new string('-', 70));
        foreach (var p in lista)
            Console.WriteLine("{0,-5} {1,-15} {2,-15} {3,-12} {4,-12} {5,10:N2}", p.Id, p.Nombres, p.Apellidos, p.Telefono, p.Ciudad, p.Balance);

        Logger.Registrar(usuarioActivo, "Mostro lista de personas");
    }

    public static void Editar(string usuarioActivo)
    {
        List<Persona> lista = LeerPersonas();
        Console.Write("Ingrese ID a editar: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID invalido."); return; }

        Persona per = lista.Find(p => p.Id == id);
        if (per == null) { Console.WriteLine("Persona no encontrada."); return; }

        Console.WriteLine("Deje en blanco para mantener el valor actual.");

        Console.Write("Nombres (" + per.Nombres + "): ");
        string val = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(val)) per.Nombres = val;

        Console.Write("Apellidos (" + per.Apellidos + "): ");
        val = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(val)) per.Apellidos = val;

        Console.Write("Telefono (" + per.Telefono + "): ");
        val = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(val)) per.Telefono = val;

        Console.Write("Ciudad (" + per.Ciudad + "): ");
        val = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(val)) per.Ciudad = val;

        Console.Write("Balance (" + per.Balance + "): ");
        val = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(val) && double.TryParse(val, out double bal) && bal >= 0)
            per.Balance = bal;

        GuardarPersonas(lista);
        Logger.Registrar(usuarioActivo, "Edito persona con ID: " + id);
        Console.WriteLine("Persona actualizada correctamente.");
    }

    public static void Eliminar(string usuarioActivo)
    {
        List<Persona> lista = LeerPersonas();
        Console.Write("Ingrese ID a eliminar: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID invalido."); return; }

        Persona per = lista.Find(p => p.Id == id);
        if (per == null) { Console.WriteLine("Persona no encontrada."); return; }

        Console.WriteLine("Datos: " + per.Nombres + " " + per.Apellidos + " | Ciudad: " + per.Ciudad + " | Balance: " + per.Balance.ToString("N2"));
        Console.Write("¿Desea eliminar esta persona? (s/n): ");
        string conf = Console.ReadLine();
        if (conf.ToLower() != "s") { Console.WriteLine("Operacion cancelada."); return; }

        lista.Remove(per);
        GuardarPersonas(lista);
        Logger.Registrar(usuarioActivo, "Elimino persona con ID: " + id);
        Console.WriteLine("Persona eliminada correctamente.");
    }

    public static void Informe(string usuarioActivo)
    {
        List<Persona> lista = LeerPersonas();
        if (lista.Count == 0) { Console.WriteLine("No hay personas registradas."); return; }

        lista.Sort((a, b) => string.Compare(a.Ciudad, b.Ciudad));

        string ciudadActual = "";
        double totalCiudad = 0;
        double totalGeneral = 0;

        foreach (var p in lista)
        {
            if (p.Ciudad != ciudadActual)
            {
                if (ciudadActual != "")
                {
                    Console.WriteLine(new string('=', 50));
                    Console.WriteLine("Total: " + ciudadActual + " " + totalCiudad.ToString("N2"));
                    Console.WriteLine();
                }
                ciudadActual = p.Ciudad;
                totalCiudad = 0;
                Console.WriteLine("Ciudad: " + ciudadActual);
                Console.WriteLine("{0,-5} {1,-15} {2,-15} {3,10}", "ID", "Nombres", "Apellidos", "Saldo");
                Console.WriteLine(new string('-', 50));
            }
            Console.WriteLine("{0,-5} {1,-15} {2,-15} {3,10:N2}", p.Id, p.Nombres, p.Apellidos, p.Balance);
            totalCiudad += p.Balance;
            totalGeneral += p.Balance;
        }

        Console.WriteLine(new string('=', 50));
        Console.WriteLine("Total: " + ciudadActual + " " + totalCiudad.ToString("N2"));
        Console.WriteLine(new string('=', 50));
        Console.WriteLine("Total General: " + totalGeneral.ToString("N2"));

        Logger.Registrar(usuarioActivo, "Genero informe por ciudad");
    }
}
