using ContactManager.Core.Common.Constants;
using FluentValidation;

namespace ContactManager.Application.Contacts.Commands.CreateContactCommand;

public class CreateContactCommandValidator : AbstractValidator<CreateContactCommand>
{
	public CreateContactCommandValidator()
	{
		RuleFor(c => c.Name)
			.MaximumLength(ContactConstants.NameMaxLength)
			.WithMessage(ContactConstants.NameMaxLengthErrorMessage)
			.NotEmpty().WithMessage(ContactConstants.NotEmptyFieldErrorMessage);

		RuleFor(c => c.JobTitle)
			.MaximumLength(ContactConstants.JobTitleMaxLength)
			.WithMessage(ContactConstants.JobTitleMaxLengthErrorMessage);

		RuleFor(c => c.MobilePhone)
			.MaximumLength(ContactConstants.MobilePhoneMaxLength)
			.WithMessage(ContactConstants.MobilePhoneMaxLengthErrorMessage)
			.NotEmpty().WithMessage(ContactConstants.NotEmptyFieldErrorMessage)
			.Matches(ContactConstants.MobilePhonePattern)
			.WithMessage(ContactConstants.MobilePhoneWrongPatternMessage);

		RuleFor(c => c.BirthDate)
			.LessThan(DateOnly.FromDateTime(DateTime.Now.AddDays(1)))
			.WithMessage(ContactConstants.BirthDateGreaterThanNowErrorMessage);
	}
}
