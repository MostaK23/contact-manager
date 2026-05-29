using MediatR;

namespace ContactManager.Application.Contacts.Commands.CreateContactCommand;

public class CreateContactCommand : IRequest<int>
{
	public string Name { get; set; } = null!;
	public string MobilePhone { get; set; } = null!;
	public string? JobTitle { get; set; }
	public DateOnly? BirthDate { get; set; }
}
