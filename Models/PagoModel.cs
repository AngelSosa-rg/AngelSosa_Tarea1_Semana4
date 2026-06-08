using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AngelSosa_Tarea4.Models
{
    public class PagoModel
    {
        [Key]
        public int PagoId { get; set; }

        [Required]
        public int ReservaId { get; set; }

        [Required(ErrorMessage = "El monto es obligatorio")]
        [Range(1, 9999)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "El método de pago es obligatorio")]
        [StringLength(50)]
        public string MetodoPago { get; set; }

        [Required(ErrorMessage = "La fecha de pago es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime FechaPago { get; set; }

        [ForeignKey("ReservaId")]
        public ReservaModel? Reserva { get; set; }
    }
}