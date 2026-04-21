public class ThroneInheritance
{
    string kingName = null;

    HashSet<string> dead = new();

    Dictionary<string, List<string>> tree = new();

    public ThroneInheritance(string kingName)
    {
        tree[kingName] = new();
        this.kingName = kingName;
    }

    public void Birth(string parentName, string childName)
    {
        if (!tree.TryGetValue(parentName, out var children))        
            tree[parentName] = children = new();

        children.Add(childName);
        tree[childName] = new();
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

            var children = tree[name];

            for (var i = 1; i <= children.Count; i++)
                stack.Push(children[^i]);
        }

        return result;
    }
}