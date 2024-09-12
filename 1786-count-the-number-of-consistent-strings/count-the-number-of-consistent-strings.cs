public class Solution
{
    public int CountConsistentStrings(string allowed, string[] words)
    {
        var chars = 0;
        var count = words.Length;

        foreach (var c in allowed)
            chars |= 1 << c;

        Console.WriteLine(Convert.ToString(chars, 2));

        foreach (var word in words)
        foreach (var c in word)
        {
            if (((1 << c) & ~chars) != 0)
            {
                count -= 1;
                break;
            }
        }

        return count;
    }
}