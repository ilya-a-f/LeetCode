public class Solution
{
    public int MakePrefSumNonNegative(int[] nums)
    {
        var sum = 0L;
        var result = 0;
        var queue = new PriorityQueue<int, int>();

        foreach (var num in nums)
        {
            //Console.WriteLine($"num={num} sum={sum} sum+num={sum + num} result={result}");

            queue.Enqueue(num, num);
            sum += num;

            if (sum < 0)
            {
                result += 1;
                sum -= queue.Dequeue();
            }
        }

        return result;
    }
}