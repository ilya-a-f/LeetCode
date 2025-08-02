public class Solution
{
    public int MinimumCardPickup(int[] cards)
    {
        var result = int.MaxValue;
        var dict = new HashSet<int>();

        for (int beg = 0, end = 0; end < cards.Length; end++)
        {
            if (!dict.Add(cards[end]))
            {
                while (!dict.Add(cards[end]))
                    dict.Remove(cards[beg++]);

                result = Math.Min(result, dict.Count + 1);
            }
        }

        return result > cards.Length ? -1 : result;
    }
}