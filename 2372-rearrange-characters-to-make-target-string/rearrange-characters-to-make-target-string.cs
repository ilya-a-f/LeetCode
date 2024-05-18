public class Solution
{
    const int size = 'z' - 'a' + 1;

    public int RearrangeCharacters(ReadOnlySpan<char> s, ReadOnlySpan<char> target)
    {
        Span<int> count1 = stackalloc int[size];
        Span<int> count2 = stackalloc int[size];

        Count(count1, s);
        Count(count2, target);

        var result = int.MaxValue;

        for (var i = 0; i < size; i++)
        {
            if (count2[i] != 0)
            {
                result = Math.Min(result, count1[i] / count2[i]);
            }
        }

        return result;
    }

    public void Count(Span<int> count, ReadOnlySpan<char> characters)
    {
        foreach (var c in characters)
            count[c - 'a'] += 1;
    }
}