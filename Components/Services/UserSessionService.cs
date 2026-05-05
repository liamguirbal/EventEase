namespace EventEase.Services;

public class UserSessionService
{
    public string UserName { get; private set; } = string.Empty;
    public string UserEmail { get; private set; } = string.Empty;

    public bool IsRegistered =>
        !string.IsNullOrWhiteSpace(UserName) &&
        !string.IsNullOrWhiteSpace(UserEmail);

    public void SetUser(string name, string email)
    {
        UserName = name;
        UserEmail = email;
    }

    public void Clear()
    {
        UserName = string.Empty;
        UserEmail = string.Empty;
    }
}