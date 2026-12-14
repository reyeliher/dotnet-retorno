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
            return $"Fecha: {Fecha.ToShortTimeString()}, Categoria: {Categoria}, Taller: {taller},  Monto: {Monto:C}, Descripcion: {Descripcion}";
        }   
    }
}
