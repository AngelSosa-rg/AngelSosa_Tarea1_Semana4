using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AngelSosa_Tarea4.Models
{
    public class HabitacionModel
    {
        [Key]
        public int HabitacionId { get; set; }

        [Required(ErrorMessage = "El número de habitación es obligatorio")]
        [StringLength(10)]
        public string Numero { get; set; }

        [Required(ErrorMessage = "El tipo de habitación es obligatorio")]
        [StringLength(50)]
        public string Tipo { get; set; }

        [Required(ErrorMessage = "El precio por noche es obligatorio")]
        [Range(1, 9999)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioNoche { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio")]
        [StringLength(30)]
        public string Estado { get; set; }

        public ICollection<ReservaModel>? Reservas { get; set; }
    }
}