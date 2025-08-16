public class FileSystem
{
    public class Folder
    {
        public Folder(int value) { Value = value; }
        public int Value { get; private set; }
        public Dictionary<string, Folder> Subfolders { get; } = new();
    }

    private Folder Root { get; } = new(-1);
    
    public bool CreatePath(string path, int value)
    {
        var folder = Root;
        var names = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        foreach (var name in names.Take(names.Length - 1))
        {
            if (!folder.Subfolders.TryGetValue(name, out folder))
                return false;
        }

        if (folder.Subfolders.ContainsKey(names[^1]))
            return false;
        
        return folder.Subfolders.TryAdd(names[^1], new(value));
    }
    
    public int Get(string path)
    {
        var current = Root;
        var names = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        foreach (var name in names)
        {
            if (!current.Subfolders.TryGetValue(name, out current))
                return -1;
        }

        return current.Value;
    }
}