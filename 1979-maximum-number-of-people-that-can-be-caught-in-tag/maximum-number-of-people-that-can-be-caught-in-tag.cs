public class Solution
{
    public int CatchMaximumAmountofPeople(int[] team, int dist)
    {
        var result = 0;
        var queue = new[] { new Queue<int>(), new Queue<int>() };

        for (int i = 0; i < team.Length; i++)
        {
            queue[team[i]].Enqueue(i);
        }

        while (queue[0].Count > 0 && queue[1].Count > 0)
        {
            var peek0 = queue[0].Peek();
            var peek1 = queue[1].Peek();

            if (peek0 < peek1 - dist)
                queue[0].Dequeue();

            if (peek0 > peek1 + dist)
                queue[1].Dequeue();

            if (peek0 >= peek1 - dist &&
                peek0 <= peek1 + dist)
            {
                result += 1;
                queue[0].Dequeue();
                queue[1].Dequeue();
            }
        }

        return result;
    }
}