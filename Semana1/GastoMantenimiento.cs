using System;
using System.Collections.Generic;
using System.Text;

namespace Semana1
{
    internal class GastoMantenimiento : Gasto
    {
        public string taller { get; set; } = "";
        public override string Describir()
        {
            return base.Describir() + $" | Taller: {taller}";
        }   
    }
}
