using ContactManager.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Application.Contacts.Commands.DeleteContactCommand;

public class DeleteContactCommandHandler : IRequestHandler<DeleteContactCommand>
{
	private readonly AppDbContext _context;

	public DeleteContactCommandHandler(AppDbContext context)
	{
		_context = context;
	}

	public async Task Handle(DeleteContactCommand request, CancellationToken cancellationToken)
	{
		_context.Contacts.Where(c => c.Id == request.ContactId).ExecuteDelete();
		await _context.SaveChangesAsync(cancellationToken);
	}
}
