public class Solution
{
    public int[] DeckRevealedIncreasing(int[] deck)
    {
        var list = new LinkedList<int>();
        list.AddFirst(deck.Max());
        
        foreach (var card in deck.OrderDescending().Skip(1))
        {
            list.AddFirst(list.Last.Value);
            list.RemoveLast();
            list.AddFirst(card);
        }

        return list.ToArray();
    }
}