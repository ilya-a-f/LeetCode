public class Solution
{
    public int MinimumCardPickup(int[] cards)
    {
        var result = int.MaxValue;
        var dict = new Dictionary<int, int>();

        for (var i = 0; i < cards.Length; i++)
        {
            if (dict.TryGetValue(cards[i], out var j))
                result = Math.Min(result, i - j + 1);

            dict[cards[i]] = i;
        }

        return result != int.MaxValue ? result : -1;
    }
}