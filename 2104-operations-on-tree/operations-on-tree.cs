public class LockingTree 
{
    int[] parent;
    int[] lockedByUser;
    Dictionary<int, List<int>> children;

    public LockingTree(int[] parent)
    {
        this.parent = parent;
        this.lockedByUser = new int[parent.Length];        
        this.children = [];
        
        for (var i = 0; i < parent.Length; i++)
        {
            if (!children.TryGetValue(parent[i], out var list))
                children[parent[i]] = list = new();
            
            list.Add(i);
        }
    }

    public bool Lock(int num, int user)
    {
        if (lockedByUser[num] != 0)
            return false;

        lockedByUser[num] = user;
        return true;
    }

    public bool Unlock(int num, int user)
    {
        if (lockedByUser[num] != user)
            return false;

        lockedByUser[num] = 0;
        return true;
    }

    public bool Upgrade(int num, int user)
    {
        if (lockedByUser[num] != 0)
            return false;
        
        for (var p = parent[num]; p != -1; p = parent[p])
            if (lockedByUser[p] != 0)
                return false;

        var locked = new List<int>();
        var stack = new Stack<int>();
        stack.Push(num);

        while (stack.TryPop(out var node))
        {
            if (lockedByUser[node] != 0)
                locked.Add(node);
            
            foreach (var child in children.GetValueOrDefault(node) ?? [])
                stack.Push(child);
        }

        if (locked.Count == 0)
            return false;
        
        foreach (var node in locked)
            lockedByUser[node] = 0;    

        lockedByUser[num] = user;
        return true;
    }
}