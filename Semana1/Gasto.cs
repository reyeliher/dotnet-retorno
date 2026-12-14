using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace Semana1
{
    internal class Gasto : IExportable
    {
        public DateTime Fecha { get; set; }
        public string Categoria { get; set; } = "";
        public decimal Monto { get; set; }
        public string Descripcion { get; set; } = "";

        public virtual string Describir()
        {
            return $"Fecha: {Fecha.ToShortDateString()}, Categoria: {Categoria}, Monto: {Monto:C}, Descripcion: {Descripcion}";
        }

        public string ToCsv()
        {
            return $"{Fecha:yyyy-MM-dd},{Categoria},{Monto.ToString(CultureInfo.InvariantCulture)},{Descripcion.Replace(",", " ")}";
        }

    }
}
