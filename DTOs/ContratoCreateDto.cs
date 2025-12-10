using System.ComponentModel.DataAnnotations;

namespace ProjectContratosApi.DTOs
{
    public class ContratoCreateDto : IValidatableObject
    {
        [Required]
        [StringLength(50)]
        public string Numero { get; set; } = string.Empty;

        [Required(ErrorMessage = "La Entidad es obligatoria.")]
        [MinLength(1, ErrorMessage = "La Entidad no puede estar vacía.")]
        [StringLength(200)]
        public string Entidad { get; set; } = string.Empty;

        [Range(2020, 2025, ErrorMessage = "La Vigencia debe estar entre 2020 y 2025.")]
        public int Vigencia { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "El Valor debe ser mayor que cero.")]
        public decimal Valor { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FechaFin < FechaInicio)
            {
                yield return new ValidationResult(
                    "La Fecha fin no puede ser menor que Fecha de inicio.",
                    new[] { nameof(FechaFin) });
            }
        }
    }
}
