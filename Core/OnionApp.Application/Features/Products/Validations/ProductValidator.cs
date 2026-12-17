using FluentValidation;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Products.Validations
{
    public class ProductValidator: AbstractValidator<Product>
    {
        public ProductValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Ürün adı boş bırakılamaz.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Ürün açıklaması boş bırakılamaz.");
            RuleFor(x => x.Stock).NotEmpty().WithMessage("Stok bilgisi boş bırakılamaz.");
            RuleFor(x => x.Price).NotEmpty().WithMessage("Fiyat bilgisi boş bırakılamaz.");
            RuleFor(x => x.CategoryId).NotEmpty().WithMessage("Kategori boş bırakılamaz.");
        }
    }
}
