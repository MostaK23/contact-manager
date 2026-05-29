namespace ContactManager.API.Models.Contact;

public record CreateContactRequest(
	string Name,
	string MobilePhone,
	string? JobTitle,
	DateOnly? BirthDate
);
