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
            return $"Fecha: {Fecha.ToShortDateString()}, Categoria: {Categoria}, Galones: {galones}, Precio por Galon: {precioPorGalon:C}, Monto: {Monto:C},  Descripcion: {Descripcion}";
        }
    }
}
