using EngiMind.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EngiMind.DataAccess.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(user => user.Id);
        builder.Property(user => user.Email).HasMaxLength(256).IsRequired();
        builder.HasIndex(user => user.Email).IsUnique();
        builder.Property(user => user.FullName).HasMaxLength(120).IsRequired();
        builder.Property(user => user.PasswordHash).HasMaxLength(512).IsRequired();
        builder.Property(user => user.IsActive).HasDefaultValue(true);
        builder.Property(user => user.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
    }
}

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");
        builder.HasKey(role => role.Id);
        builder.Property(role => role.Name).HasMaxLength(32).IsRequired();
        builder.HasIndex(role => role.Name).IsUnique();
    }
}

public sealed class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("UserRoles");
        builder.HasKey(userRole => new { userRole.UserId, userRole.RoleId });
        builder.Property(userRole => userRole.AssignedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.HasOne(userRole => userRole.User)
            .WithMany(user => user.UserRoles)
            .HasForeignKey(userRole => userRole.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(userRole => userRole.Role)
            .WithMany(role => role.UserRoles)
            .HasForeignKey(userRole => userRole.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class EngineeringFieldConfiguration : IEntityTypeConfiguration<EngineeringField>
{
    public void Configure(EntityTypeBuilder<EngineeringField> builder)
    {
        builder.ToTable("EngineeringFields");
        builder.HasKey(field => field.Id);
        builder.Property(field => field.Name).HasMaxLength(100).IsRequired();
        builder.Property(field => field.Slug).HasMaxLength(100).IsRequired();
        builder.Property(field => field.Description).HasMaxLength(1000);
        builder.HasIndex(field => field.Name).IsUnique();
        builder.HasIndex(field => field.Slug).IsUnique();
    }
}

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(category => category.Id);
        builder.Property(category => category.Name).HasMaxLength(120).IsRequired();
        builder.Property(category => category.Slug).HasMaxLength(120).IsRequired();
        builder.Property(category => category.Description).HasMaxLength(1000);
        builder.HasIndex(category => new { category.EngineeringFieldId, category.Slug }).IsUnique();
        builder.HasOne(category => category.EngineeringField)
            .WithMany(field => field.Categories)
            .HasForeignKey(category => category.EngineeringFieldId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(category => category.ParentCategory)
            .WithMany(parent => parent!.Subcategories)
            .HasForeignKey(category => category.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("Documents", table =>
            table.HasCheckConstraint("CK_Documents_FileSizeBytes", "[FileSizeBytes] > 0"));
        builder.HasKey(document => document.Id);
        builder.Property(document => document.Title).HasMaxLength(255).IsRequired();
        builder.Property(document => document.FileName).HasMaxLength(255).IsRequired();
        builder.Property(document => document.ContentType).HasMaxLength(100).IsRequired();
        builder.Property(document => document.StoragePath).HasMaxLength(1024).IsRequired();
        builder.Property(document => document.ProcessingStatus).HasConversion<string>().HasMaxLength(32);
        builder.Property(document => document.ProcessingStatus)
            .HasDefaultValue(EngiMind.Entities.Enums.DocumentProcessingStatus.Pending);
        builder.Property(document => document.ProcessingError).HasMaxLength(2000);
        builder.Property(document => document.UploadedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.HasIndex(document => document.ProcessingStatus);
        builder.HasIndex(document => document.UploadedAt);
        builder.HasOne(document => document.Category)
            .WithMany(category => category.Documents)
            .HasForeignKey(document => document.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(document => document.UploadedByUser)
            .WithMany(user => user.UploadedDocuments)
            .HasForeignKey(document => document.UploadedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class DocumentChunkConfiguration : IEntityTypeConfiguration<DocumentChunk>
{
    public void Configure(EntityTypeBuilder<DocumentChunk> builder)
    {
        builder.ToTable("DocumentChunks");
        builder.HasKey(chunk => chunk.Id);
        builder.Property(chunk => chunk.Content).IsRequired();
        builder.Property(chunk => chunk.QdrantPointId).HasMaxLength(100);
        builder.Property(chunk => chunk.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.HasIndex(chunk => new { chunk.DocumentId, chunk.ChunkIndex }).IsUnique();
        builder.HasIndex(chunk => chunk.QdrantPointId)
            .IsUnique()
            .HasFilter("[QdrantPointId] IS NOT NULL");
        builder.HasOne(chunk => chunk.Document)
            .WithMany(document => document.Chunks)
            .HasForeignKey(chunk => chunk.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("Conversations");
        builder.HasKey(conversation => conversation.Id);
        builder.Property(conversation => conversation.Title).HasMaxLength(200).IsRequired();
        builder.Property(conversation => conversation.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(conversation => conversation.UpdatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.HasIndex(conversation => new { conversation.UserId, conversation.UpdatedAt });
        builder.HasOne(conversation => conversation.User)
            .WithMany(user => user.Conversations)
            .HasForeignKey(conversation => conversation.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(conversation => conversation.EngineeringField)
            .WithMany(field => field.Conversations)
            .HasForeignKey(conversation => conversation.EngineeringFieldId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("Messages");
        builder.HasKey(message => message.Id);
        builder.Property(message => message.Role).HasConversion<string>().HasMaxLength(32);
        builder.Property(message => message.Content).IsRequired();
        builder.Property(message => message.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.HasIndex(message => new { message.ConversationId, message.CreatedAt });
        builder.HasOne(message => message.Conversation)
            .WithMany(conversation => conversation.Messages)
            .HasForeignKey(message => message.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class MessageSourceConfiguration : IEntityTypeConfiguration<MessageSource>
{
    public void Configure(EntityTypeBuilder<MessageSource> builder)
    {
        builder.ToTable("MessageSources");
        builder.HasKey(source => source.Id);
        builder.Property(source => source.RelevanceScore).HasPrecision(9, 6);
        builder.HasIndex(source => new { source.MessageId, source.SourceOrder }).IsUnique();
        builder.HasIndex(source => new { source.MessageId, source.DocumentChunkId }).IsUnique();
        builder.HasOne(source => source.Message)
            .WithMany(message => message.Sources)
            .HasForeignKey(source => source.MessageId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(source => source.DocumentChunk)
            .WithMany(chunk => chunk.MessageSources)
            .HasForeignKey(source => source.DocumentChunkId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class FeedbackConfiguration : IEntityTypeConfiguration<Feedback>
{
    public void Configure(EntityTypeBuilder<Feedback> builder)
    {
        builder.ToTable("Feedbacks", table =>
            table.HasCheckConstraint("CK_Feedbacks_Rating", "[Rating] >= 1 AND [Rating] <= 5"));
        builder.HasKey(feedback => feedback.Id);
        builder.Property(feedback => feedback.Comment).HasMaxLength(2000);
        builder.Property(feedback => feedback.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.HasIndex(feedback => new { feedback.UserId, feedback.MessageId }).IsUnique();
        builder.HasOne(feedback => feedback.User)
            .WithMany(user => user.Feedbacks)
            .HasForeignKey(feedback => feedback.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(feedback => feedback.Message)
            .WithMany(message => message.Feedbacks)
            .HasForeignKey(feedback => feedback.MessageId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
