using FluentValidation;
using IplMerchStore.Application.Dtos;

namespace IplMerchStore.Application.Validators;

public class CheckoutRequestValidator : AbstractValidator<CheckoutRequest>
{
    public CheckoutRequestValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
