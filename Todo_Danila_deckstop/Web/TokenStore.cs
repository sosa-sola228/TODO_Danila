using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace TodoApp.Web;

public sealed class TokenStore
{
    private readonly ConcurrentDictionary<string, int> _tokens = new();

    public string Issue(int userId)
    {
        string token = Convert.ToHexString(RandomNumberGenerator.GetBytes(24)).ToLowerInvariant();
        _tokens[token] = userId;
        return token;
    }

    public bool TryGetUserId(string token, out int userId)
    {
        return _tokens.TryGetValue(token, out userId);
    }
}
