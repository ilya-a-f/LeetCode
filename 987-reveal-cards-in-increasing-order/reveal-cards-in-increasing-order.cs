public class Solution
{
    public int[] DeckRevealedIncreasing(int[] deck)
    {
        var list = new LinkedList<int>();
        
        foreach (var card in deck.OrderDescending())
        {
            if (list.Any())
            {
                var last = list.Last;
                list.RemoveLast();
                list.AddFirst(last);
            }

            list.AddFirst(card);
        }

        return list.ToArray();
    }
}