public class Solution
{
    public long FindScore(int[] nums)
    {
        var score = 0L;
        var marked = new bool[nums.Length];
        var order = nums.Select((n, i) => (n, i)).Order();

        foreach (var (num, index) in order)
        {
            if (!marked[index])
            {
                score += num;
                marked[index] = true;

                if (index - 1 >= 0)
                    marked[index - 1] = true;

                if (index + 1 < nums.Length)
                    marked[index + 1] = true;
            }
        }

        return score;
    }
}