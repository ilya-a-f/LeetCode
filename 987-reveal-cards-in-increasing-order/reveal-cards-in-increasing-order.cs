public class Solution
{
    public int[] DeckRevealedIncreasing(int[] deck)
    {
        Array.Sort(deck, (a, b) => b.CompareTo(a));

        var list = new LinkedList<int>();
        list.AddFirst(deck.First());

        foreach (var card in deck.Skip(1))
        {
            var last = list.Last;
            list.RemoveLast();
            list.AddFirst(last);
            list.AddFirst(card);
        }

        return list.ToArray();
    }
}