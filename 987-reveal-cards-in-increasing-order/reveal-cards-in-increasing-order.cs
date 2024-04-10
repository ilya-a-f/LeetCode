public class Solution
{
    public int[] DeckRevealedIncreasing(int[] deck)
    {
        Array.Sort(deck, (a, b) => b.CompareTo(a));
        var list = new LinkedList<int>();
        list.AddFirst(deck.First());
        
        foreach (var card in deck.Skip(1))
        {
            list.AddFirst(list.Last.Value);
            list.AddFirst(card);
            list.RemoveLast();
        }

        return list.ToArray();
    }
}