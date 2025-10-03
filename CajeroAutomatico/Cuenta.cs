using System;
using System.Collections.Generic;
using System.IO;

namespace CajeroAutomatico
{
    public class Cuenta
    {
        public string Usuario { get; private set; }
        public string Clave { get; private set; }
        public decimal Saldo { get; private set; }
        private List<Movimiento> movimientos;

        private string rutaDatos => Path.Combine(GestorUsuarios.RutaBase, $"{Usuario}_datos.txt");
        private string rutaMovimientos => Path.Combine(GestorUsuarios.RutaBase, $"{Usuario}_movimientos.txt");

        public Cuenta(string usuario, string clave, decimal saldo)
        {
            Usuario = usuario;
            Clave = clave;
            Saldo = saldo;
            movimientos = new List<Movimiento>();
        }

        /// <summary>
        /// Realiza un depósito y guarda el movimiento.
        /// </summary>
        public void Depositar(decimal monto)
        {
            if (monto <= 0)
            {
                Console.WriteLine("Monto inválido.");
                return;
            }
            Saldo += monto;
            movimientos.Add(new Movimiento("Depósito", monto));
            Console.WriteLine($"Depósito realizado. Nuevo saldo: {Saldo:C}");
        }

        /// <summary>
        /// Realiza un retiro si hay saldo suficiente.
        /// </summary>
        public void Retirar(decimal monto)
        {
            if (monto <= 0 || monto > Saldo)
            {
                Console.WriteLine("Monto inválido o insuficiente.");
                return;
            }
            Saldo -= monto;
            movimientos.Add(new Movimiento("Retiro", -monto));
            Console.WriteLine($"Retiro realizado. Nuevo saldo: {Saldo:C}");
        }

        /// <summary>
        /// Consulta el saldo actual.
        /// </summary>
        public decimal ConsultarSaldo() => Saldo;

        /// <summary>
        /// Devuelve los últimos 5 movimientos.
        /// </summary>
        public List<Movimiento> UltimosMovimientos()
        {
            int cantidad = 5;
            if (movimientos.Count <= cantidad)
                return new List<Movimiento>(movimientos);

            return movimientos.GetRange(movimientos.Count - cantidad, cantidad);
        }

        /// <summary>
        /// Cambia la clave de la cuenta si coincide la clave actual.
        /// </summary>
        public bool CambiarClave(string claveActual, string claveNueva)
        {
            if (Clave == claveActual)
            {
                Clave = claveNueva;
                Console.WriteLine("Clave cambiada con éxito.");
                return true;
            }
            Console.WriteLine("Clave incorrecta.");
            return false;
        }

        /// <summary>
        /// Transferencia de dinero entre usuarios.
        /// </summary>
        public void Transferir(string destino, decimal monto)
        {
            if (monto <= 0 || monto > Saldo)
            {
                Console.WriteLine("Monto inválido o insuficiente.");
                return;
            }

            string rutaDestino = Path.Combine(GestorUsuarios.RutaBase, $"{destino}_datos.txt");
            if (!File.Exists(rutaDestino))
            {
                Console.WriteLine("El usuario destino no existe.");
                return;
            }

            // Descontar al origen
            Saldo -= monto;
            movimientos.Add(new Movimiento($"Transferencia a {destino}", -monto));

            // Actualizar saldo destino
            var lineas = File.ReadAllLines(rutaDestino);
            decimal saldoDestino = decimal.Parse(lineas[2]) + monto;
            lineas[2] = saldoDestino.ToString();
            File.WriteAllLines(rutaDestino, lineas);

            // Registrar movimiento en destino
            string rutaMovDest = Path.Combine(GestorUsuarios.RutaBase, $"{destino}_movimientos.txt");
            File.AppendAllText(rutaMovDest, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss};Transferencia recibida de {Usuario};{monto}\n");

            Console.WriteLine("Transferencia exitosa.");
        }

        /// <summary>
        /// Guarda en archivos planos los datos de la cuenta y los movimientos.
        /// </summary>
        public void Guardar()
        {
            File.WriteAllLines(rutaDatos, new string[] { Usuario, Clave, Saldo.ToString() });

            foreach (var mov in movimientos)
                File.AppendAllText(rutaMovimientos, $"{mov.Fecha:yyyy-MM-dd HH:mm:ss};{mov.Descripcion};{mov.Monto}\n");

            movimientos.Clear();
        }

        /// <summary>
        /// Cargar movimientos previos desde archivos.
        /// </summary>
        public void Cargar()
        {
            if (File.Exists(rutaMovimientos))
            {
                foreach (var linea in File.ReadAllLines(rutaMovimientos))
                {
                    var partes = linea.Split(';');
                    if (partes.Length == 3 && decimal.TryParse(partes[2], out decimal monto))
                    {
                        DateTime fecha = DateTime.Parse(partes[0]);
                        movimientos.Add(new Movimiento(partes[1], monto, fecha));
                    }
                }
            }
        }
    }
}
