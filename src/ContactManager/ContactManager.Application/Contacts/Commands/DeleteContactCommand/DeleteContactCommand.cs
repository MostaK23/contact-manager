using MediatR;

namespace ContactManager.Application.Contacts.Commands.DeleteContactCommand;

public class DeleteContactCommand : IRequest
{
	public int ContactId { get; set; }
}
