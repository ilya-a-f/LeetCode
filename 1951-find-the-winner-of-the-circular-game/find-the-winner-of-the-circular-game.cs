public class Solution
{
    public int FindTheWinner(int n, int k)
    {
        var range = Enumerable.Range(1, n);
        var list = new LinkedList<int>(range);
        var cur = list.First;

        while (list.Count != 1)
        {
            var skip = k % list.Count;

            while (skip --> 0)
                cur = cur.Next ?? list.First;

            //cur = cur.Next ?? list.First;
            list.Remove(cur.Previous ?? list.Last);
        }

        return list.First.Value;
    }
}