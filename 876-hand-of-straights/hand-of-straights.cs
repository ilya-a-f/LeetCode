public class Solution
{
    public bool IsNStraightHand(int[] hand, int groupSize)
    {
        if (hand.Length % groupSize != 0)
            return false;

        var cards = hand.GroupBy(h => h)
            .ToDictionary(g => g.Key, g => g.Count());

        while (cards.Any())
        {
            var card = cards.Keys.First();

            while (cards.ContainsKey(card - 1))
                card = card - 1;

            for (var i = 0; i < groupSize; i++)
            {
                if (!cards.ContainsKey(card + i))
                    return false;

                if (--cards[card + i] == 0)
                    cards.Remove(card + i);
            }
        }

        return true;
    }
}