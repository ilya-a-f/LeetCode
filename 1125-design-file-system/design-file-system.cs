using static System.StringSplitOptions;

public class FileSystem
{
    record Folder(int Value)
    {
        Dictionary<string, Folder> Subfolders = new();

        public Folder this[string name]
        {
            get => Subfolders.GetValueOrDefault(name);
            set => Subfolders.TryAdd(name, value);
        }
    }

    Folder Root = new(int.MinValue);

    public bool CreatePath(string path, int value)
    {
        var folder = Root;
        var names = path.Split('/', RemoveEmptyEntries);

        for (var i = 0; i < names.Length - 1; i++)
        {
            folder = folder[names[i]];
            if (folder is null)
                return false;
        }

        if (folder[names[^1]] != null)
            return false;

        folder[names[^1]] = new(value);
        return true;
    }

    public int Get(string path)
    {
        var folder = Root;
        var names = path.Split('/', RemoveEmptyEntries);

        for (var i = 0; i < names.Length; i++)
        {
            folder = folder[names[i]];
            if (folder is null)
                return -1;
        }

        return folder.Value;
    }
}