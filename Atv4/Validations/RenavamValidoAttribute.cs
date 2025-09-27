using System.ComponentModel.DataAnnotations;

namespace Atv4.Validations
{
    public class RenavamValidoAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var renavam = value as string;
            if (string.IsNullOrWhiteSpace(renavam)) return ValidationResult.Success;

            if (!ValidarRenavam(renavam))
                return new ValidationResult(ErrorMessage);

            return ValidationResult.Success;
        }

        private bool ValidarRenavam(string renavam)
        {
            if (renavam.Length != 11) return false;

            int soma = 0;
            int[] pesos = { 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            for (int i = 0; i < 10; i++)
                soma += (renavam[i] - '0') * pesos[i];

            int resto = soma % 11;
            int digito = resto < 2 ? 0 : 11 - resto;

            return digito == (renavam[10] - '0');
        }
    }
}