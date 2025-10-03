using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CajeroAutomatico
{
    public static class GestorUsuarios
    {
        public static string RutaBase { get; set; } = @"C:\Users\sebas\Documents\CajeroAutomatico\";

        private static string ArchivoUsuarios => Path.Combine(RutaBase, "usuarios.txt");

        public static List<string> CargarUsuarios()
        {
            Directory.CreateDirectory(RutaBase);

            if (!File.Exists(ArchivoUsuarios))
            {
                File.WriteAllText(ArchivoUsuarios, "");
                return new List<string>();
            }

            return File.ReadAllLines(ArchivoUsuarios)
                       .Where(l => !string.IsNullOrWhiteSpace(l))
                       .Select(l => l.Trim())
                       .ToList();
        }

        public static Cuenta ValidarCredenciales(string usuario, string clave)
        {
            string rutaDatos = Path.Combine(RutaBase, $"{usuario}_datos.txt");
            if (!File.Exists(rutaDatos)) return null;

            var lineas = File.ReadAllLines(rutaDatos);
            if (lineas.Length < 2) return null;

            string user = lineas[0].Trim();
            string pass = lineas[1].Trim();

            if (user == usuario && pass == clave)
            {
                decimal saldo = 0;
                if (lineas.Length >= 3) decimal.TryParse(lineas[2], out saldo);
                var cuenta = new Cuenta(usuario, clave, saldo);
                cuenta.Cargar();
                return cuenta;
            }

            return null;
        }

        public static bool CrearCuenta(string usuario, string clave, decimal saldoInicial = 0)
        {
            Directory.CreateDirectory(RutaBase);
            var usuarios = CargarUsuarios();
            if (usuarios.Contains(usuario)) return false;

            var list = new List<string>(usuarios) { usuario };
            File.WriteAllLines(ArchivoUsuarios, list);

            string rutaDatos = Path.Combine(RutaBase, $"{usuario}_datos.txt");
            File.WriteAllLines(rutaDatos, new string[] { usuario, clave, saldoInicial.ToString() });

            string rutaMov = Path.Combine(RutaBase, $"{usuario}_movimientos.txt");
            File.WriteAllText(rutaMov, string.Empty);

            return true;
        }
    }
}
