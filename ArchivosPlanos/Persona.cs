using System;
using System.Collections.Generic;
using System.Text;

class Persona
{
    public int Id { get; set; }
    public string Nombres { get; set; }
    public string Apellidos { get; set; }
    public string Telefono { get; set; }
    public string Ciudad { get; set; }
    public double Balance { get; set; }

    public Persona(int id, string nombres, string apellidos, string telefono, string ciudad, double balance)
    {
        Id = id;
        Nombres = nombres;
        Apellidos = apellidos;
        Telefono = telefono;
        Ciudad = ciudad;
        Balance = balance;
    }

    public override string ToString()
    {
        return Id + "," + Nombres + "," + Apellidos + "," + Telefono + "," + Ciudad + "," + Balance;
    }
}