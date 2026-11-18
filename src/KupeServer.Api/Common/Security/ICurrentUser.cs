namespace KupeServer.Api.Common.Security;

public interface ICurrentUser
{
    Guid Id { get; }
}