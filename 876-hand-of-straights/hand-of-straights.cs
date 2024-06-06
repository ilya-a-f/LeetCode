public class Solution
{
    public bool IsNStraightHand(int[] hand, int groupSize)
    {
        if(hand.Length % groupSize != 0)
            return false;

        var cards = hand.GroupBy(h => h)
            .ToDictionary(g => g.Key, g => g.Count());

        while (cards.Any())
        {
            var card = cards.Keys.First();
            while (cards.ContainsKey(card - 1))
                card = card - 1;

            for (var i = card; i < card + groupSize; i++)
            {
                if (!cards.ContainsKey(i))
                    return false;

                if (--cards[i] == 0)
                    cards.Remove(i);
            }
        }

        return true;
    }
}