using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AngelSosa_Tarea4.Models
{
    public class ReservaModel
    {
        [Key]
        public int ReservaId { get; set; }

        [Required]
        public int ClienteId { get; set; }

        [Required]
        public int HabitacionId { get; set; }

        [Required(ErrorMessage = "La fecha de entrada es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime FechaEntrada { get; set; }

        [Required(ErrorMessage = "La fecha de salida es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime FechaSalida { get; set; }

        [ForeignKey("ClienteId")]
        public ClienteModel? Cliente { get; set; }

        [ForeignKey("HabitacionId")]
        public HabitacionModel? Habitacion { get; set; }

        public ICollection<PagoModel>? Pagos { get; set; }

        public ICollection<ServicioModel>? Servicios { get; set; }
    }
}