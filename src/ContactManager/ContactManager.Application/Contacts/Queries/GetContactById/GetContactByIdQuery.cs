using MediatR;

namespace ContactManager.Application.Contacts.Queries.GetContactById;

public class GetContactByIdQuery : IRequest<ContactByIdDto?>
{
	public int ContactId { get; set; }
}
