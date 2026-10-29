using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Storage.Queries.GetUploadUrl
{
    public class GetUploadUrlQueryValidator : AbstractValidator<GetUploadUrlQuery>
    {
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        public GetUploadUrlQueryValidator()
        {
            RuleFor(x => x.FileName)
                .NotEmpty().WithMessage("FileName is required.");

            RuleFor(x => x.FileName)
                .Must(HasAllowedExtension).WithMessage("Invalid file type.");
        }

        private bool HasAllowedExtension(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return Array.IndexOf(_allowedExtensions, extension) >= 0;
        }
    }
}