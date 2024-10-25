public class Solution
{
    public class Folder
    {
        public bool Inserted;
        public Dictionary<string, Folder> SubFolders = new();
    }

    public IList<string> RemoveSubfolders(string[] folders)
    {
        Array.Sort(folders);
        var root = new Folder();
        var result = new List<string>();

        foreach (var folder in folders)
            if (TryInsert(root, folder))
                result.Add(folder);
        
        return result;
    }

    private bool TryInsert(Folder root, string folder)
    {
        var current = root;

        foreach (var dir in folder.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (current.SubFolders.TryGetValue(dir, out var subfolder))
            {
                if (subfolder.Inserted)
                    return false;
                else
                    current = subfolder;
            }
            else
            {
                current = current.SubFolders[dir] = new();
            }
        }

        return current.Inserted = true;
    }
}