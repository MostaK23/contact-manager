using MediatR;

namespace ContactManager.Application.Contacts.Queries.GetContacts;

public class GetContactsQuery : IRequest<IEnumerable<ContactDto>>
{
}
