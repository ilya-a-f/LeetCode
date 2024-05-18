public class Solution
{
    const int size = 'z' - 'a' + 1;

    public int RearrangeCharacters(string s, string target)
    {
        var count1 = Count(s);
        var count2 = Count(target);
        var result = int.MaxValue;

        for (var i = 0; i < size; i++)
            if (count2[i] != 0)
                result = Math.Min(result, count1[i] / count2[i]);

        return result;
    }

    public int[] Count(string characters)
    {
        var counter = new int[size];

        foreach (var c in characters)
            counter[c - 'a'] += 1;

        return counter;
    }
}