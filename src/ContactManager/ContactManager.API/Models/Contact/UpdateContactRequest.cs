namespace ContactManager.API.Models.Contact;

public record UpdateContactRequest(
	int Id,
	string Name,
	string MobilePhone,
	string? JobTitle,
	DateOnly? BirthDate
);
