using System;
using System.Collections.Generic;
using System.Text;

namespace Semana1
{
    internal class GastoCombustible : Gasto
    {
        public decimal galones { get; set; }
        public decimal precioPorGalon { get; set; }

        public override string Describir()
        {
            return base.Describir() + $" | Galones: {galones}, Precio por galón: {precioPorGalon:C}";
        }
    }
}
