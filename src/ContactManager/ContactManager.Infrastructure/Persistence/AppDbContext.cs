using ContactManager.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ContactManager.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
	{
		Database.EnsureCreated();
	}

	public DbSet<Contact> Contacts { get; set; } = null!;

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);
		modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

		modelBuilder.Entity<Contact>().HasData(
			new Contact
			{
				Id = 1,
				Name = "Contact 1",
				JobTitle = "Job Title 1",
				MobilePhone = "+123456789",
				BirthDate = DateOnly.FromDateTime(DateTime.Now),
			}, new Contact
			{
				Id = 2,
				Name = "Contact 2",
				JobTitle = "Job Title 2",
				MobilePhone = "+987654321",
				BirthDate = DateOnly.FromDateTime(DateTime.Now),
			}, new Contact
			{
				Id = 3,
				Name = "Contact 3",
				JobTitle = "Job Title 3",
				MobilePhone = "+678912345",
				BirthDate = DateOnly.FromDateTime(DateTime.Now),
			}
		);

	}
}
