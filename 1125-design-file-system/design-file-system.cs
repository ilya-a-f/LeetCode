using static System.StringSplitOptions;

public class FileSystem
{
    public record Folder(int Value)
    {
        private Dictionary<string, Folder> Subfolders = new();

        public Folder this[string name]
        {
            get => Subfolders.GetValueOrDefault(name);
            set => Subfolders.TryAdd(name, value);
        }
    }

    private Folder Root { get; } = new(-1);
    
    public bool CreatePath(string path, int value)
    {
        var names = path.Split('/', RemoveEmptyEntries);
        var folder = Root;

        for (var i = 0; i < names.Length - 1; i++)
            if ((folder = folder[names[i]]) is null)
                return false;

        if (folder[names[^1]] != null)
            return false;

        folder[names[^1]] = new(value);
        return true;
    }

    public int Get(string path)
    {
        var names = path.Split('/', RemoveEmptyEntries);
        var folder = Root;

        for (var i = 0; i < names.Length; i++)
            if ((folder = folder[names[i]]) is null)
                return -1;

        return folder.Value;
    }
}