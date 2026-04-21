public class ThroneInheritance
{
    string kingName = null;

    HashSet<string> dead = new();

    Dictionary<string, List<string>> tree = new();

    public ThroneInheritance(string kingName)
    {
        this.kingName = kingName;
        tree[kingName] = new();
    }

    public void Birth(string parentName, string childName)
    {
        if (!tree.TryGetValue(parentName, out var children))
            tree[parentName] = children = new();

        children.Add(childName);
    }

    public void Death(string name)
    {
        dead.Add(name);
    }

    public IList<string> GetInheritanceOrder()
    {
        var result = new List<string>();
        var stack = new Stack<string>();
        stack.Push(kingName);

        while (stack.TryPop(out var name))
        {
            if (!dead.Contains(name))
                result.Add(name);

            if (!tree.TryGetValue(name, out var children))
                continue;

            for (var i = 1; i <= children.Count; i++)
                stack.Push(children[^i]);
        }

        return result;
    }
}