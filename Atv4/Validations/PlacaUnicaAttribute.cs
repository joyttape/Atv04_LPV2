using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Atv4.Validations
{
    public class PlacaUnicaAttribute : ValidationAttribute
    {
        private static readonly HashSet<string> PlacasCadastradas = new HashSet<string>();

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var placa = value as string;
            if (string.IsNullOrWhiteSpace(placa)) return ValidationResult.Success;

            if (PlacasCadastradas.Contains(placa.ToUpper()))
                return new ValidationResult(ErrorMessage);

            PlacasCadastradas.Add(placa.ToUpper());
            return ValidationResult.Success;
        }
    }
}