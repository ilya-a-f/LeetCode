public class Solution
{
    public int NumDifferentIntegers(string word)
    {
        var set = new HashSet<string>();
        var num = null as string;

        foreach (var ch in word.Append('.'))
        {
            if (char.IsDigit(ch))
            {
                num += ch;
            }
            else
            {
                set.Add(num?.TrimStart('0'));
                num = null;
            }
        }

        return set.Count(s => s is not null);
    }
}