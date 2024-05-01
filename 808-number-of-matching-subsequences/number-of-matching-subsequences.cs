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
            return word.All(ch =>
                charPositions.ContainsKey(ch) &&
                TryFindCharNextPosition(ch, ref position));
        });

        bool TryFindCharNextPosition(char ch, ref int position)
        {
            var positions = charPositions[ch];
            var i = Math.Abs(positions.BinarySearch(position) + 1);
            position = positions.ElementAtOrDefault(i);
            return i != positions.Count;
        }
    }
}