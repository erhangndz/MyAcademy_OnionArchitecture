using FluentValidation;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Categories.Validations
{
    public class CategoryValidator: AbstractValidator<Category>
    {
        public CategoryValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Kategori Adı Boş bırakılamaz.")
                                .MinimumLength(3).WithMessage("Kategori Adı en az 3 karakter olmalıdır.");
        }
    }
}
