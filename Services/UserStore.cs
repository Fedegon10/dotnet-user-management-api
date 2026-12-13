namespace UserManagement.Api;

// The exercise uses a thread-safe in-memory store. Data resets on restart.
public sealed class UserStore
{
    private readonly object gate = new();
    private readonly Dictionary<int, User> users = new();
    private int nextId = 1;

    public IReadOnlyList<User> GetAll()
    {
        lock (gate) return users.Values.OrderBy(u => u.Id).ToArray();
    }

    public User? Get(int id)
    {
        lock (gate) return users.GetValueOrDefault(id);
    }

    private bool EmailExists(string email, int? exceptId = null) =>
        users.Values.Any(u => u.Id != exceptId &&
            string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));

    public User? Create(UserInput input)
    {
        lock (gate)
        {
            if (EmailExists(input.Email)) return null;
            var user = new User(nextId++, input.Name, input.Email);
            users.Add(user.Id, user);
            return user;
        }
    }

    public (User? User, bool Duplicate) Update(int id, UserInput input)
    {
        lock (gate)
        {
            if (!users.ContainsKey(id)) return (null, false);
            if (EmailExists(input.Email, id)) return (null, true);
            var updated = new User(id, input.Name, input.Email);
            users[id] = updated;
            return (updated, false);
        }
    }

    public bool Delete(int id)
    {
        lock (gate) return users.Remove(id);
    }
}
