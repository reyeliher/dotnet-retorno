namespace GastosApi
{
    public static class ValidadorGasto
    {
        public static bool EsValido(Gasto gasto)
        {
            if (gasto is null)
                return false;

            if (gasto.Monto <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(gasto.Categoria))
                return false;

            return true;
        }
    }
}
