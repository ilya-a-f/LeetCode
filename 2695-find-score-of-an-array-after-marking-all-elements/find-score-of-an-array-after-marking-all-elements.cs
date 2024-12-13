public class Solution
{
    public long FindScore(int[] nums)
    {
        var score = 0L;
        var len = nums.Length;
        var marked = new bool[len];
        var order = nums.Select((n, i) => (n, i)).Order();

        foreach (var (num, index) in order)
        {
            if (!marked[index])
            {
                score += num;
                marked[index] = true;

                if (index - 1 >= 0)
                    marked[index - 1] = true;

                if (index + 1 < len)
                    marked[index + 1] = true;
            }
        }

        return score;
    }
}