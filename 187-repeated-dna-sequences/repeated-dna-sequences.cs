public class Solution
{
    const int Len = 10;

    public IList<string> FindRepeatedDnaSequences(string s)
    {
        var unique = new HashSet<string>();
        var result = new HashSet<string>();

        for (var i = 0; i < s.Length - Len + 1; i++)
        {
            var sequence = s.Substring(i, Len);
            if (!unique.Add(sequence))
                result.Add(sequence);
        }

        return result.ToList();
    }
}