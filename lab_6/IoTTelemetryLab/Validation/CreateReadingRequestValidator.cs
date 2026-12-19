using FluentValidation;
using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Settings;
using Microsoft.Extensions.Options;

namespace IoTTelemetryLab.Validation;

public class CreateReadingRequestValidator : AbstractValidator<CreateReadingRequest>
{
    private static readonly string[] AllowedAxes = { "X", "Y", "Z" };

    public CreateReadingRequestValidator(IOptions<TelemetrySettings> options)
    {
        var limits = options.Value;

        RuleFor(x => x.Axis)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Вісь обов'язкова.")
            .Must(axis => axis is not null && AllowedAxes.Contains(axis))
                .WithMessage("Вісь має бути одним із значень: X, Y, Z.");

        RuleFor(x => x.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Значення показу обов'язкове.")
            .InclusiveBetween(limits.MinValue, limits.MaxValue)
                .WithMessage("Значення показу має бути від {From} до {To}.");

        RuleFor(x => x.Timestamp)
            .Must(ts => ts <= DateTime.UtcNow.AddMinutes(1))
            .When(x => x.Timestamp.HasValue)
            .WithMessage("Час показу не може бути в майбутньому.");
    }
}
