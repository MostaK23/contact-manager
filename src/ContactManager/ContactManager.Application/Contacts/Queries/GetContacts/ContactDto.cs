namespace ContactManager.Application.Contacts.Queries.GetContacts;

public record ContactDto(
	int Id,
	string Name,
	string MobilePhone,
	string? JobTitle,
	DateOnly? BirthDate
);