namespace Electro_Hogar.Models
{
    public class Productos
    {
        public int Id_Producto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }

        public int Stock { get; set; }
        public decimal Precio { get; set; }
    }
}
