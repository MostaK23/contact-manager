using ContactManager.Core.Common.Constants;
using ContactManager.Core.Common.Exceptions;
using ContactManager.Core.Entities;
using ContactManager.Infrastructure.Persistence;
using MediatR;

namespace ContactManager.Application.Contacts.Commands.CreateContactCommand;

public class CreateContactCommandHandler : IRequestHandler<CreateContactCommand, int>
{
	private readonly AppDbContext _context;

	public CreateContactCommandHandler(AppDbContext context)
	{
		_context = context;
	}

	public async Task<int> Handle(CreateContactCommand request, CancellationToken cancellationToken)
	{
		var isMobilePhoneExists = _context.Contacts.Any(c => c.MobilePhone == request.MobilePhone);
		if (isMobilePhoneExists)
		{
			throw new BusinessRuleException(ContactConstants.ContactWithThisMobilePhoneAlreadyExists);
		}

		var contact = new Contact
		{
			Name = request.Name,
			JobTitle = request.JobTitle,
			MobilePhone = request.MobilePhone,
			BirthDate = request.BirthDate,
		};

		_context.Contacts.Add(contact);
		await _context.SaveChangesAsync(cancellationToken);

		return contact.Id;
	}
}
