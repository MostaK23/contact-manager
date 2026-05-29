using ContactManager.Core.Common.Constants;
using ContactManager.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContactManager.Infrastructure.Persistence.Configurations;

public class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
	public void Configure(EntityTypeBuilder<Contact> builder)
	{
		builder.HasKey(c => c.Id);
		builder.HasIndex(c => c.MobilePhone)
			.IsUnique();

		builder.Property(c => c.Name)
			.HasMaxLength(ContactConstants.NameMaxLength)
			.IsRequired();

		builder.Property(c => c.JobTitle)
			.HasMaxLength(ContactConstants.JobTitleMaxLength);

		builder.Property(c => c.MobilePhone)
			.HasMaxLength(ContactConstants.MobilePhoneMaxLength)
			.IsRequired();

		builder.Property(c => c.BirthDate);
	}
}
