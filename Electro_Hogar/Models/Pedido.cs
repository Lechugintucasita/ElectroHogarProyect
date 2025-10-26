using System.ComponentModel.DataAnnotations;

namespace Electro_Hogar.Models
{
    public class Pedido
    {
        public int Id_Pedido { get; set; }

        public string Estado_Pedido { get; set; }

        public string Total_Pedido { get; set; }

       
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "El nombre solo debe contener letras y espacios")]
        public string Nombre { get; set; }


        [Required(ErrorMessage = "El DNI es obligatorio")]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "El DNI debe tener 8 dígitos")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe contener solo 8 números")]
        public string Dni { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [RegularExpression(@"^9\d{8}$", ErrorMessage = "El teléfono debe comenzar con el número 9 y tener 9 dígitos numéricos")]
        public string Telefono { get; set; }


        [Required(ErrorMessage = "La dirección es obligatoria")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Correo electrónico inválido")]
        public string Correo { get; set; }

        public string Id_Cliente { get; set; }
    }
}
