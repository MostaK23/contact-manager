using ContactManager.API.Models.Contact;
using ContactManager.Application.Contacts.Commands.CreateContactCommand;
using ContactManager.Application.Contacts.Commands.DeleteContactCommand;
using ContactManager.Application.Contacts.Commands.UpdateContactCommand;
using ContactManager.Application.Contacts.Queries.GetContactById;
using ContactManager.Application.Contacts.Queries.GetContacts;
using Microsoft.AspNetCore.Mvc;

namespace ContactManager.API.Controllers;

public class ContactsController : BaseController
{
	[HttpGet]
	public async Task<ActionResult<IEnumerable<ContactDto>>> GetAll()
	{
		var contacts = await Mediator.Send(new GetContactsQuery());
		return Ok(contacts);
	}

	[HttpGet("{contactId:int}")]
	public async Task<ActionResult<ContactByIdDto>> GetById(int contactId)
	{
		var contact = await Mediator.Send(new GetContactByIdQuery
		{
			ContactId = contactId
		});

		return Ok(contact);
	}

	[HttpPost]
	public async Task<ActionResult<int>> Create([FromBody] CreateContactRequest request)
	{
		var createdContactId = await Mediator.Send(new CreateContactCommand
		{
			Name = request.Name,
			JobTitle = request.JobTitle,
			MobilePhone = request.MobilePhone,
			BirthDate = request.BirthDate,
		});

		return CreatedAtAction(nameof(GetById), new { contactId = createdContactId }, new {});
	}

	[HttpPut]
	public async Task<ActionResult> Update([FromBody] UpdateContactRequest request)
	{
		await Mediator.Send(new UpdateContactCommand
		{
			ContactId = request.Id,
			Name = request.Name,
			JobTitle = request.JobTitle,
			MobilePhone = request.MobilePhone,
			BirthDate = request.BirthDate,
		});

		return NoContent();
	}

	[HttpDelete("{contactId:int}")]
	public async Task<ActionResult> Delete(int contactId)
	{
		await Mediator.Send(new DeleteContactCommand
		{
			ContactId = contactId
		});

		return Ok();
	}
}
