using static System.StringSplitOptions;

public class Solution
{
    public class Folder
    {
        public bool Inserted;
        public Dictionary<string, Folder> SubFolders = new();
    }

    public IList<string> RemoveSubfolders(string[] folders)
    {
        folders = folders.OrderBy(f => f.Length).ToArray();
        var root = new Folder();
        var result = new List<string>();

        foreach (var folder in folders)
            if (TryInsert(root, folder))
                result.Add(folder);
        
        return result;
    }

    private bool TryInsert(Folder cur, string folder)
    {
        foreach (var name in folder.Split('/', RemoveEmptyEntries))
        {
            if (!cur.SubFolders.TryGetValue(name, out var sub))
                cur = cur.SubFolders[name] = new();
            else if (!sub.Inserted)
                cur = sub;
            else
                return false;
        }

        return cur.Inserted = true;
    }
}