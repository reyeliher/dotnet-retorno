using System;
using System.Collections.Generic;
using System.Text;

namespace Semana1
{
    internal class GastoCombustible : Gasto
    {
        public decimal Galones { get; set; }
        public decimal PrecioPorGalon { get; set; }

        public override string Describir()
        {
            return base.Describir() + $" | Galones: {Galones}, Precio por galón: {PrecioPorGalon:C}";
        }
    }
}
