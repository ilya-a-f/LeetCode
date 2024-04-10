public class Solution
{
    public int[] DeckRevealedIncreasing(int[] deck)
    {
        var list = new LinkedList<int>();
        
        foreach (var card in deck.OrderDescending())
        {
            if (list.Any())
            {
                list.AddFirst(list.Last.Value);
                list.RemoveLast();
            }

            list.AddFirst(card);
        }

        return list.ToArray();
    }
}