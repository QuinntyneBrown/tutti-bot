namespace TuttiBot.Application.Security;

public interface ISessionStore
{
    void Add(Session session);

    Session? Find(string idHash);

    void Touch(string idHash, DateTimeOffset at);

    void Remove(string idHash);
}
