using ContactManager.Core.Common.Exceptions;
using ContactManager.Core.Entities;
using ContactManager.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Application.Contacts.Queries.GetContactById;

public class GetContactByIdQueryHandler : IRequestHandler<GetContactByIdQuery, ContactByIdDto?>
{
	private readonly AppDbContext _context;

	public GetContactByIdQueryHandler(AppDbContext context)
	{
		_context = context;
	}

	public async Task<ContactByIdDto?> Handle(GetContactByIdQuery request, CancellationToken cancellationToken)
	{
		var contact = await _context.Contacts.AsNoTracking()
			.FirstOrDefaultAsync(c => c.Id == request.ContactId, cancellationToken)
			?? throw new EntityNotFoundException(nameof(Contact), request.ContactId);

		return new ContactByIdDto(
			Id: contact.Id, 
			Name: contact.Name, 
			MobilePhone: contact.MobilePhone, 
			JobTitle: contact.JobTitle, 
			BirthDate: contact.BirthDate
		);
	}
}
