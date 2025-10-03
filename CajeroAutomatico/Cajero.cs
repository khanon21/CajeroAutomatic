using System;
using System.Collections.Generic;

namespace CajeroAutomatico
{
    public class Cajero
    {
        private Cuenta cuenta;
        private List<string> usuariosDisponibles;

        public Cajero(Cuenta cuenta, List<string> usuariosDisponibles)
        {
            this.cuenta = cuenta;
            this.usuariosDisponibles = usuariosDisponibles;
        }

        public void LimpiarPantalla() => Console.Clear();

        public void Ejecutar()
        {
            bool salir = false;
            while (!salir)
            {
                LimpiarPantalla();
                Console.WriteLine("=== Cajero Automático ===");
                Console.WriteLine("Usuarios disponibles:");
                foreach (var u in GestorUsuarios.CargarUsuarios())
                    Console.WriteLine($"- {u}");
                Console.WriteLine("--------------------------");
                Console.WriteLine("1. Iniciar Sesión");
                Console.WriteLine("2. Crear Usuario");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        IniciarSesion();
                        break;
                    case "2":
                        CrearUsuario();
                        break;
                    case "3":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void IniciarSesion()
        {
            LimpiarPantalla();
            Console.Write("Usuario: ");
            string usuario = Console.ReadLine();
            Console.Write("Clave: ");
            string clave = Console.ReadLine();

            var cuenta = GestorUsuarios.ValidarCredenciales(usuario, clave);
            if (cuenta != null)
            {
                this.cuenta = cuenta;
                MenuCuenta();
            }
            else
            {
                Console.WriteLine("Credenciales incorrectas o usuario no existe.");
                Console.ReadKey();
            }
        }

        private void CrearUsuario()
        {
            LimpiarPantalla();
            Console.Write("Ingrese nuevo usuario: ");
            string usuario = Console.ReadLine();
            Console.Write("Ingrese clave: ");
            string clave = Console.ReadLine();

            if (GestorUsuarios.CrearCuenta(usuario, clave))
                Console.WriteLine("Usuario creado con éxito.");
            else
                Console.WriteLine("El usuario ya existe.");

            Console.ReadKey();
        }

        private void MenuCuenta()
        {
            bool salir = false;
            while (!salir)
            {
                LimpiarPantalla();
                Console.WriteLine($"=== Bienvenido {cuenta.Usuario} ===");
                Console.WriteLine("1. Consultar Saldo");
                Console.WriteLine("2. Retirar Dinero");
                Console.WriteLine("3. Depositar Dinero");
                Console.WriteLine("4. Ver últimos 5 Movimientos");
                Console.WriteLine("5. Cambiar Clave");
                Console.WriteLine("6. Transferir Dinero a otro usuario");
                Console.WriteLine("7. Cerrar Sesión");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine($"Saldo actual: {cuenta.ConsultarSaldo():C}");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Write("Monto a retirar: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal retiro))
                            cuenta.Retirar(retiro);
                        else
                            Console.WriteLine("Monto inválido.");
                        Console.ReadKey();
                        break;

                    case "3":
                        Console.Write("Monto a depositar: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal deposito))
                            cuenta.Depositar(deposito);
                        else
                            Console.WriteLine("Monto inválido.");
                        Console.ReadKey();
                        break;

                    case "4":
                        var ultimos = cuenta.UltimosMovimientos();
                        if (ultimos.Count == 0)
                            Console.WriteLine("No hay movimientos.");
                        else
                            foreach (var mov in ultimos)
                                Console.WriteLine(mov);
                        Console.ReadKey();
                        break;

                    case "5":
                        Console.Write("Ingrese clave actual: ");
                        string actual = Console.ReadLine();
                        Console.Write("Ingrese nueva clave: ");
                        string nueva = Console.ReadLine();
                        cuenta.CambiarClave(actual, nueva);
                        Console.ReadKey();
                        break;

                    case "6":
                        Console.WriteLine("Usuarios disponibles para transferir:");
                        foreach (var u in GestorUsuarios.CargarUsuarios())
                            if (u != cuenta.Usuario) Console.WriteLine($"- {u}");

                        Console.Write("Usuario destino: ");
                        string destino = Console.ReadLine();
                        Console.Write("Monto a transferir: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal monto))
                            cuenta.Transferir(destino, monto);
                        else
                            Console.WriteLine("Monto inválido.");
                        Console.ReadKey();
                        break;

                    case "7":
                        cuenta.Guardar();
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
