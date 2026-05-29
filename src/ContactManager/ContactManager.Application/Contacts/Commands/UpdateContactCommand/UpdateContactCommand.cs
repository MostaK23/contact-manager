using MediatR;

namespace ContactManager.Application.Contacts.Commands.UpdateContactCommand;

public class UpdateContactCommand : IRequest<bool>
{
	public int ContactId { get; set; }
	public string Name { get; set; } = null!;
	public string MobilePhone { get; set; } = null!;
	public string? JobTitle { get; set; }
	public DateOnly? BirthDate { get; set; }
}
