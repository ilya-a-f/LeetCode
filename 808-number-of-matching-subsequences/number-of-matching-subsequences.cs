public class Solution
{
    public int NumMatchingSubseq(string s, string[] words)
    {
        var charPositions = Enumerable.Range(0, s.Length)
            .GroupBy(position => s[position])
            .ToDictionary(g => g.Key, g => g.ToList());

        return words.Count(word =>
        {
            var position = -1;
            return word.All(ch => TryFindCharNextPosition(ch, ref position));
        });

        bool TryFindCharNextPosition(char ch, ref int position)
        {
            if (!charPositions.TryGetValue(ch, out var positions))
                return false;

            var i = positions.BinarySearch(position + 1);
            i = i < 0 ? ~i : i;
            if (i == positions.Count)
                return false;

            position = positions[i];
            return true;
        }
    }
}