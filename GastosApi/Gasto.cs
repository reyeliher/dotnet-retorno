namespace GastosApi
{
    public class Gasto
    {
        public int Id { get; set; }
        public DateOnly Fecha { get; set; }
        public string Categoria { get; set; } = "";
        public Decimal Monto { get; set; }
        public string Descripcion { get; set; } = "";

    }
}
