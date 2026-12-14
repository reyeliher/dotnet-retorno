using System;
using System.Collections.Generic;
using System.Text;

namespace Semana1
{
    internal class Gasto
    {
        public DateTime Fecha { get; set; }
        public string Categoria { get; set; } = "";
        public decimal Monto { get; set; }
        public string Descripcion { get; set; } = "";

        public virtual string Describir()
        {
            return $"Fecha: {Fecha.ToShortTimeString()}, Categoria: {Categoria}, Monto: {Monto:C}, Descripcion: {Descripcion}";
        }

    }
}
