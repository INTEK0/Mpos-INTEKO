using FluentValidation;

namespace WindowsFormsApp2.Validations
{
    public class SalePersonnelValidation : AbstractValidator<Entities.SalePersonnel>
    {
        public SalePersonnelValidation()
        {
            RuleFor(x=> x.FullName).NotEmpty().WithMessage("Satış personelinin adı daxil edilmədi");
        }
    }
}
