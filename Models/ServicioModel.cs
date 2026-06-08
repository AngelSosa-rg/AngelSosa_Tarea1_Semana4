using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AngelSosa_Tarea4.Models
{
    public class ServicioModel
    {
        [Key]
        public int ServicioId { get; set; }

        [Required]
        public int ReservaId { get; set; }

        [Required(ErrorMessage = "El nombre del servicio es obligatorio")]
        [StringLength(80)]
        public string NombreServicio { get; set; }

        [Required(ErrorMessage = "El costo es obligatorio")]
        [Range(1, 9999)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Costo { get; set; }

        [Required(ErrorMessage = "La fecha del servicio es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime FechaServicio { get; set; }

        [ForeignKey("ReservaId")]
        public ReservaModel? Reserva { get; set; }
    }
}