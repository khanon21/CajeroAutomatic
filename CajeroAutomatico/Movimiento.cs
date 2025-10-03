using System;

namespace CajeroAutomatico
{
    public class Movimiento
    {
        public string Descripcion { get; private set; }
        public decimal Monto { get; private set; }
        public DateTime Fecha { get; private set; }

        public Movimiento(string descripcion, decimal monto)
        {
            Descripcion = descripcion;
            Monto = monto;
            Fecha = DateTime.Now;
        }

        public Movimiento(string descripcion, decimal monto, DateTime fecha)
        {
            Descripcion = descripcion;
            Monto = monto;
            Fecha = fecha;
        }

        public override string ToString()
        {
            return $"{Fecha:dd/MM/yyyy HH:mm:ss} | {Descripcion} | {Monto:C}";
        }
    }
}
