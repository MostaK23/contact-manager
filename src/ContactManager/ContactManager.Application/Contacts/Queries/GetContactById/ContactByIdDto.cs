namespace ContactManager.Application.Contacts.Queries.GetContactById;

public record ContactByIdDto(
	int Id,
	string Name,
	string MobilePhone,
	string? JobTitle,
	DateOnly? BirthDate
);