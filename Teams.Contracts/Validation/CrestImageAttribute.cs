using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Teams.Contracts.Validation
{
    internal class CrestImageAttribute: ValidationAttribute
    {
        const int MaxImageSizeInBytes = 5 * 1024 * 1024; // 5 MB
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
            {
                return ValidationResult.Success;
            }

            if(value is not byte[] imageData || imageData.Length == 0)
            {
                return new ValidationResult("Invalid crest image.");
            }

            if(imageData.Length > MaxImageSizeInBytes)
            {
                return new ValidationResult("Crest image is too large. Maximum size allowed is 5 MB.");
            }

            // PNG signature
            byte[] pngSignature =
            [
                0x89, 0x50, 0x4E, 0x47,
                0x0D, 0x0A, 0x1A, 0x0A
            ];

            // JPEG signature
            byte[] jpegSignature =
            [
                0xFF, 0xD8, 0xFF
            ];

            bool isPng = imageData.Take(8).SequenceEqual(pngSignature);
            bool isJpeg = imageData.Take(3).SequenceEqual(jpegSignature);
            if (!isPng && !isJpeg)
            {
                return new ValidationResult("Only PNG and JPEG images are supported.");
            }

            return ValidationResult.Success;
        }
    }
}
