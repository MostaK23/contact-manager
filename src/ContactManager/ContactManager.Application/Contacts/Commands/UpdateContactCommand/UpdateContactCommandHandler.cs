using ContactManager.Core.Common.Constants;
using ContactManager.Core.Common.Exceptions;
using ContactManager.Core.Entities;
using ContactManager.Infrastructure.Persistence;
using MediatR;

namespace ContactManager.Application.Contacts.Commands.UpdateContactCommand;

public class UpdateContactCommandHandler : IRequestHandler<UpdateContactCommand, bool>
{
	private readonly AppDbContext _context;

	public UpdateContactCommandHandler(AppDbContext context)
	{
		_context = context;
	}

	public async Task<bool> Handle(UpdateContactCommand request, CancellationToken cancellationToken)
	{
		var mobilePhoneExists = _context.Contacts
			.Any(c => c.MobilePhone == request.MobilePhone && c.Id != request.ContactId);
		if (mobilePhoneExists)
		{
			throw new BusinessRuleException(ContactConstants.ContactWithThisMobilePhoneAlreadyExists);
		}

		var contact = await _context.Contacts.FindAsync([request.ContactId], cancellationToken: cancellationToken)
			?? throw new EntityNotFoundException(nameof(Contact), request.ContactId);

		contact.Name = request.Name;
		contact.JobTitle = request.JobTitle;
		contact.MobilePhone = request.MobilePhone;
		contact.BirthDate = request.BirthDate;

		await _context.SaveChangesAsync(cancellationToken);

		return true;
	}
}
