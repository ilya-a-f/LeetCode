public class Solution
{
    public string DecodeMessage(string key, string message)
    {
        var table = new Dictionary<char, char>();

        foreach (var c in key.Where(char.IsLetter))
            table.TryAdd(c, (char)(table.Count + 'a'));
        
        table.Add(' ', ' ');

        return string.Concat(message.Select(c => table[c]));        
    }
}