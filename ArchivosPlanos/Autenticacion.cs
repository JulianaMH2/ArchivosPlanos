using System;
using System.IO;

class Autenticacion
{
    private static string archivoUsuarios = "Users.txt";

    public static string Login()
    {
        int intentos = 0;

        while (intentos < 3)
        {
            Console.Write("Usuario: ");
            string usuario = Console.ReadLine();
            Console.Write("Contraseña: ");
            string password = Console.ReadLine();

            string[] lineas = File.ReadAllLines(archivoUsuarios);
            foreach (string linea in lineas)
            {
                string[] partes = linea.Split(',');
                if (partes.Length < 3) continue;

                string user = partes[0].Trim();
                string pass = partes[1].Trim();
                bool activo = partes[2].Trim().ToLower() == "true";

                if (user == usuario && pass == password)
                {
                    if (!activo)
                    {
                        Console.WriteLine("Usuario bloqueado. Contacte al administrador.");
                        return null;
                    }
                    Console.WriteLine("Acceso concedido. Bienvenido " + usuario + "!");
                    Logger.Registrar(usuario, "Inicio de sesion exitoso");
                    return usuario;
                }
            }

            intentos++;
            Console.WriteLine("Credenciales incorrectas. Intento " + intentos + " de 3.");

            if (intentos == 3)
            {
                BloquearUsuario(usuario);
                Console.WriteLine("Usuario bloqueado por demasiados intentos fallidos.");
                return null;
            }
        }
        return null;
    }

    private static void BloquearUsuario(string usuario)
    {
        string[] lineas = File.ReadAllLines(archivoUsuarios);
        for (int i = 0; i < lineas.Length; i++)
        {
            string[] partes = lineas[i].Split(',');
            if (partes.Length >= 3 && partes[0].Trim() == usuario)
            {
                lineas[i] = partes[0] + "," + partes[1] + ",false";
            }
        }
        File.WriteAllLines(archivoUsuarios, lineas);
        Logger.Registrar(usuario, "Usuario bloqueado por intentos fallidos");
    }
}