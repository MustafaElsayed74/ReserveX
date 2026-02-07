using FluentValidation;
using TravelPlatform.Application.DTOs.Tours;

namespace TravelPlatform.Application.Validators;

public class CreateTourRequestValidator : AbstractValidator<CreateTourRequest>
{
    public CreateTourRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Summary).NotEmpty().MaximumLength(500);
        RuleFor(x => x.FullDescription).NotEmpty().MaximumLength(5000);
        RuleFor(x => x.Duration).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Location).NotEmpty().MaximumLength(200);
        RuleFor(x => x.MainImageUrl).MaximumLength(500);
        RuleFor(x => x.Languages).MaximumLength(500);
        RuleFor(x => x.CancellationPolicy).MaximumLength(1000);
        RuleFor(x => x.MeetingPoint).MaximumLength(500);
        RuleFor(x => x.ProviderInfo).MaximumLength(500);
        RuleFor(x => x.Difficulty).IsInEnum();

        RuleForEach(x => x.PriceTiers).SetValidator(new CreateTourPriceTierValidator());
        RuleForEach(x => x.Images).SetValidator(new CreateTourImageValidator());
    }
}

public class UpdateTourRequestValidator : AbstractValidator<UpdateTourRequest>
{
    public UpdateTourRequestValidator()
    {
        Include(new CreateTourRequestValidator());
    }
}

public class CreateTourPriceTierValidator : AbstractValidator<CreateTourPriceTierRequest>
{
    public CreateTourPriceTierValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.AdultPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ChildPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.InfantPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Currency).NotEmpty().Length(3);
    }
}

public class CreateTourImageValidator : AbstractValidator<CreateTourImageRequest>
{
    public CreateTourImageValidator()
    {
        RuleFor(x => x.Url).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Caption).MaximumLength(200);
        RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
    }
}

public class CheckAvailabilityRequestValidator : AbstractValidator<CheckAvailabilityRequest>
{
    public CheckAvailabilityRequestValidator()
    {
        RuleFor(x => x.ScheduleId).GreaterThan(0);
        RuleFor(x => x.Adults).GreaterThanOrEqualTo(1).WithMessage("At least 1 adult is required.");
        RuleFor(x => x.Children).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Infants).GreaterThanOrEqualTo(0);
    }
}
