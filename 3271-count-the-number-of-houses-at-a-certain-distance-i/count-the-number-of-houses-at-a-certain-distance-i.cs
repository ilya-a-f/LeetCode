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

                TryNext(house + 1, step);
                TryNext(house - 1, step);

                if (house == x)
                    TryNext(y, step);
                
                if (house == y)
                    TryNext(x, step);
            }    

            void TryNext(int next, int step)
            {
                if (next < 1 || next > n ||
                    visited[next])
                    return;
            
                visited[next] = true;
                queue.Enqueue(next);
                result[step] += 1;
            }
        }
    }
}