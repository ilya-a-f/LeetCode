public class Solution
{
    public int[] DeckRevealedIncreasing(int[] deck) => deck
        .OrderDescending()
        .Aggregate(new LinkedList<int>(), (list, card) =>
        {
            if (list.Any())
            {
                list.AddFirst(list.Last.Value);
                list.RemoveLast();
            }

            list.AddFirst(card);
            return list;
        })
        .ToArray();
}