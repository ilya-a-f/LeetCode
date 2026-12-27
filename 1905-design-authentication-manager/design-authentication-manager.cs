public class AuthenticationManager
{
    record struct Token(string TokenId, int ExpireTime);

    int timeToLive;
    LinkedList<Token> expirationQueue = new();
    Dictionary<string, LinkedListNode<Token>> tokens = new();

    public AuthenticationManager(int timeToLive)
    {
        this.timeToLive = timeToLive;
    }

    public void Generate(string tokenId, int currentTime)
    {
        RemoveExpiredTokens(currentTime);
        var token = new Token(tokenId, currentTime + timeToLive);
        var node = expirationQueue.AddLast(token);
        tokens.Add(tokenId, node);
    }

    public void Renew(string tokenId, int currentTime)
    {
        RemoveExpiredTokens(currentTime);
        if (!tokens.TryGetValue(tokenId, out var node))
            return;

        var token = node.Value;
        expirationQueue.Remove(node);
        var renewedToken = token with { ExpireTime = currentTime + timeToLive };
        var renewedNode = expirationQueue.AddLast(renewedToken);
        tokens[tokenId] = renewedNode;
    }

    public int CountUnexpiredTokens(int currentTime)
    {
        RemoveExpiredTokens(currentTime);
        return expirationQueue.Count;
    }

    public void RemoveExpiredTokens(int currentTime)
    {
        while (expirationQueue.Count > 0 &&
            expirationQueue.First.Value.ExpireTime <= currentTime)
        {
            tokens.Remove(expirationQueue.First.Value.TokenId);
            expirationQueue.RemoveFirst();
        }
    }
}