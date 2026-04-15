public class Solution
{
    public int[] CountOfPairs(int n, int x, int y)
    {
        var result = new int[n];

        for (var i = 1; i <= n; i++)
            StartFromHouse(i);

        return result;

        void StartFromHouse(int start)
        {
            var queue = new Queue<int>();
            var visited = new bool[n + 1];
            visited[start] = true;
            queue.Enqueue(start);

            for (var step = 0; queue.Count > 0; step++)
            for (var count = queue.Count; count > 0; count--)
            {
                var house = queue.Dequeue();                    

                if (house + 1 <= n)
                    TryNext(house + 1);

                if (house - 1 >= 1)
                    TryNext(house - 1);

                if (house == x)
                    TryNext(y);

                if (house == y)
                    TryNext(x);

                void TryNext(int next)
                {
                    if (!visited[next])
                    {
                        visited[next] = true;
                        queue.Enqueue(next);
                        result[step] += 1;
                    }
                }
            }
        }
    }
}