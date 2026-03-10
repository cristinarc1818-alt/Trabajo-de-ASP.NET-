using System.ComponentModel.DataAnnotations;

namespace Proyecto_de_c_.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = "";

        [StringLength(500)]
        public string? Descripcion { get; set; }

        [Range(1, 1000000)]
        public decimal Precio { get; set; }

        [Range(0, 10000)]
        public int Stock { get; set; }

        [Required]
        public string CodigoSku { get; set; } = "";

        public bool Activo { get; set; }
    }
}
