using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Teams.Contracts.Validation
{
    internal class EstablishedDateAttribute: ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not DateOnly date)
            {
                return new ValidationResult("Invalid date format.");
            }

            if(date == default)
            {
                return new ValidationResult("Established date is required.");
            }

            if (date > DateOnly.FromDateTime(DateTime.Today))
            {
                return new ValidationResult("Established date cannot be in the future.");
            }
            return ValidationResult.Success;
        }
           
    }
}
