public class CombinationIterator
{
    string characters;
    int combinationIndex = 0;
    List<string> allCombinations = new();

    public CombinationIterator(string characters, int combinationLength)
    {
        var buffer = new char[combinationLength];
        var used = new bool[characters.Length];
        this.characters = characters;
        Generate(buffer, used, 0, 0);
    }

    void Generate(char[] buffer, bool[] used, int index, int from)
    {
        if (index == buffer.Length)
        {
            allCombinations.Add(new string(buffer));
            return;
        }

        for (var i = from; i < characters.Length; i++)
        {
            if (used[i])
                continue;

            used[i] = true;
            buffer[index] = characters[i];
            Generate(buffer, used, index + 1, i + 1);
            used[i] = false;
        }
    }

    public string Next() => allCombinations[combinationIndex++];

    public bool HasNext() => combinationIndex < allCombinations.Count;
}