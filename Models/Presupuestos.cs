using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TP07.Models
{
    public class Presupuestos
    {
          public int IdPresupuesto { get; set; }
        public string nombreDestinatario { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Lista de renglones (detalle del presupuesto)
        public List<PresupuestosDetalle> detalle { get; set; } = new List<PresupuestosDetalle>();

        // Monto total SIN IVA
        public double MontoPresupuesto()
        {
            double total = 0;

            foreach (var item in detalle)
            {
                // precio es int, cantidad es int → lo paso a double
                double subtotal = item.producto.precio * item.cantidad;
                total = total + subtotal;
            }

            return total;
        }

        // Monto total CON IVA (21%)
        public double MontoPresupuestoConIva()
        {
            double montoSinIva = MontoPresupuesto();
            double montoConIva = montoSinIva * 1.21;
            return montoConIva;
        }

        // Cantidad total de productos (suma de cantidades del detalle)
        public int CantidadProductos()
        {
            int totalCantidad = 0;

            foreach (var item in detalle)
            {
                totalCantidad = totalCantidad + item.cantidad;
            }

            return totalCantidad;
        }
    }
}