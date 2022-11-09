using BlogIn.Domain.Common.Interfaces;

namespace BlogIn.Infrastructure.Common.Services;
public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}