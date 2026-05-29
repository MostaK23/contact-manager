using ContactManager.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Application.Contacts.Queries.GetContacts;

public class GetContactsQueryHandler : IRequestHandler<GetContactsQuery, IEnumerable<ContactDto>>
{
	private readonly AppDbContext _context;

	public GetContactsQueryHandler(AppDbContext context)
	{
		_context = context;
	}

	public async Task<IEnumerable<ContactDto>> Handle(GetContactsQuery request, CancellationToken cancellationToken)
	{
		return await _context.Contacts.AsNoTracking()
			.Select(c => new ContactDto(
				Id: c.Id, 
				Name: c.Name,
				MobilePhone: c.MobilePhone,
				JobTitle: c.JobTitle,
				BirthDate: c.BirthDate
			)).ToListAsync(cancellationToken);
	}
}
