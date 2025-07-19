using static System.StringSplitOptions;

public class Solution
{
    public class Folder
    {
        public bool Added;
        public Dictionary<string, Folder> Subs = new();
    }

    public IList<string> RemoveSubfolders(string[] folders)
    {
        var root = new Folder();
        return folders.Order(StringComparer.Ordinal).Where(TryAdd).ToList();

        bool TryAdd(string folder)
        {
            var cur = root;

            foreach (var name in folder.Split('/', RemoveEmptyEntries))
            {
                if (!cur.Subs.TryGetValue(name, out var sub))
                    cur = cur.Subs[name] = new();
                else if (sub.Added)
                    return false;
                else
                    cur = sub;
            }

            return cur.Added = true;
        }
    }
}