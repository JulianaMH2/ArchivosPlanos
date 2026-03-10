using System;
using System.Collections.Generic;
using System.Text;


class Logger
{
    private static string archivoLog = "log.txt";

    public static void Registrar(string usuario, string operacion)
    {
        string linea = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | Usuario: " + usuario + " | " + operacion;
        File.AppendAllText(archivoLog, linea + Environment.NewLine);
    }
}