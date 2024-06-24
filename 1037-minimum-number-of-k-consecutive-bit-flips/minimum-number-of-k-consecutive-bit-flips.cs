public class Solution
{
    public int MinKBitFlips(int[] nums, int k)
    {
        var result = 0;
        var queue = new Queue<int>();

        for (var i = 0; i < nums.Length; i++)
        {
            var flips = queue.Count;

            //Console.WriteLine($"i={i} flips={flips} num={nums[i]} n+f={nums[i] + flips}");

            if ((nums[i] + flips) % 2 == 0)
            {
                result += 1;
                queue.Enqueue(i + k - 1);
                //Console.WriteLine($"result={result} queue={string.Join(",", queue)}");
            }

            if (queue.TryPeek(out var peek) && peek == i)
                queue.Dequeue();

            //Console.WriteLine("after " + string.Join(",", queue));
        }

        return queue.Any() ? -1 : result;
    }
}