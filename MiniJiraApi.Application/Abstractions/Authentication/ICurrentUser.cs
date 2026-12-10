namespace MiniJiraApi.Application.Abstractions.Authentication;

public interface ICurrentUser
{
    Guid GetUserId();
}