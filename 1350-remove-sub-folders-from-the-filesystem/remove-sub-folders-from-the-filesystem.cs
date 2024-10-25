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
        var root = new Folder();
        return folders.Order().Where(TryInsert).ToList();

        bool TryInsert(string folder)
        {
            var cur = root;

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
}