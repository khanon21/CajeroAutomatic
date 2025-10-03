using System;
using System.Collections.Generic;

namespace CajeroAutomatico
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Cajero Automático";

            // Cargar lista de usuarios desde archivo
            List<string> usuarios = GestorUsuarios.CargarUsuarios();

            Cajero cajero = new Cajero(null, usuarios);
            cajero.Ejecutar();
        }
    }
}
