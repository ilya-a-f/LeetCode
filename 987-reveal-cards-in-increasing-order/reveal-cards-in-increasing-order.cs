public class Solution
{
    public int[] DeckRevealedIncreasing(int[] deck)
    {
        var list = new Queue<int>();
        
        foreach (var card in deck.OrderDescending())
        {
            if (list.TryDequeue(out var last))
            {
                list.Enqueue(last);
            }

            list.Enqueue(card);
        }

        return list.Reverse().ToArray();
    }
}