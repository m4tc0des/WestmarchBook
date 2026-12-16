namespace WestmarchBook.Domain.Messaging;

public sealed record AccountDeletionMessage(int UserId, DateTime ScheduledAt);
