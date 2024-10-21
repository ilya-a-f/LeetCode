public class Solution
{
    public int FindTheWinner(int n, int k)
    {
        var range = Enumerable.Range(1, n);
        var list = new LinkedList<int>(range);
        var winner = list.First;

        while (list.Count > 1)
        {
            var skip = (k - 1) % list.Count;

            while (skip --> 0)
                winner = winner.Next ?? list.First;

            var loser = winner;
            winner = winner.Next ?? list.First;
            list.Remove(loser);
        }

        return winner.Value;
    }
}