using FluentValidation;
using Frontend.Client;

namespace Frontend.Validators
{
    public class SaleDtoValidator : AbstractValidator<SaleDto>
    {
        public SaleDtoValidator()
        {
            RuleFor(x => x.Details)
                .NotEmpty().WithMessage("La venta debe tener productos");
            RuleForEach(x => x.Details).ChildRules(detail =>
            {
                detail.RuleFor(x => x.ProductId).GreaterThan(0).WithMessage("El id del producto debe ser mayor a cero");
                detail.RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero");
            });

            RuleFor(x => x.Date)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("La fecha no puede ser del futuro");

            //RuleFor(x => x.Price)
            //    .GreaterThan(0).WithMessage("El precio debe ser mayor a $ 0");

            //RuleFor(x => x.Price)
            //    .Must((product, price) => price > product.Cost)
            //    .WithMessage("El precio debe ser mayor al costo");

        }
    }
}