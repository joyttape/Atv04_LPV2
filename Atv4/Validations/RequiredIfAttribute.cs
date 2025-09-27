using System.ComponentModel.DataAnnotations;

namespace Atv4.Validations
{
    public class RequiredIfAttribute : ValidationAttribute
    {
        private readonly string _propertyName;
        private readonly int _minValue;

        public RequiredIfAttribute(string propertyName, int minValue)
        {
            _propertyName = propertyName;
            _minValue = minValue;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var property = validationContext.ObjectType.GetProperty(_propertyName);
            if (property == null)
                return new ValidationResult($"Propriedade {_propertyName} não encontrada.");

            var propertyValue = (int)property.GetValue(validationContext.ObjectInstance);

            if (propertyValue > _minValue && value == null)
                return new ValidationResult(ErrorMessage);

            return ValidationResult.Success;
        }
    }
}