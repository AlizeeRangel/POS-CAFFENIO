namespace POS_CAFFENIO.Models
{
    public static class RolesSistema
    {
        public const string Administrador = "Administrador";
        public const string Caja = "Caja";
        public const string Ventas = "Ventas";
        public const string Usuario = "Usuario";

        public const string PuedeVender = Administrador + "," + Caja + "," + Usuario + ",Admin";
        public const string PuedeGestionarProductos = Administrador + "," + Caja + "," + Ventas + ",Admin";
    }
}
