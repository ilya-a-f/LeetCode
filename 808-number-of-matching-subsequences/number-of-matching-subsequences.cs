public class Solution
{
    public int NumMatchingSubseq(string s, string[] words)
    {
        var charPositions = Enumerable.Range(0, s.Length)
            .GroupBy(position => s[position])
            .ToDictionary(g => g.Key, g => g.ToArray());

        return words.Count(word =>
        {
            var position = -1;
            return word.All(ch => TryFindCharNextPosition(ch, ref position));
        });

        bool TryFindCharNextPosition(char ch, ref int position)
        {
            if (!charPositions.TryGetValue(ch, out var positions))
                return false;

            var left = 0;
            var right = positions.Length;

            while (left < right)
            {
                var mid = left + (right - left) / 2;

                if (positions[mid] > position)
                    right = mid;
                else
                    left = mid + 1;
            }

            if (left == positions.Length)
                return false;

            position = positions[left];
            return true;
        }
    }
}