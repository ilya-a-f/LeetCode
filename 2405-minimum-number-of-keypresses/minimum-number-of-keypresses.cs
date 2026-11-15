public class Solution
{
    public int MinimumKeypresses(string s)
    {
        var result = 0;
        Span<int> freq = stackalloc int['z' - 'a' + 1];

        foreach (var c in s)
            freq[c - 'a'] += 1;

        freq.Sort();
        freq.Reverse();
        var index = 0;

        Map(freq, ref index, 1);
        Map(freq, ref index, 2);
        Map(freq, ref index, 3);
        return result;

        void Map(Span<int> freq, ref int index,  int presses)
        {
            var count = 9;

            while (index < freq.Length && count > 0)
            {
                if (freq[index] > 0)
                {
                    result += freq[index] * presses;
                    count -= 1;
                }

                index += 1;
            }
        }

        return result;
    }
}