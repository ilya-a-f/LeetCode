public class Solution
{
    public long FindScore(int[] nums)
    {
        var len = nums.Length;
        var marked = new bool[len];
        var score = 0L;        
        var order = nums.Select((num, index) => (num, index)).Order();
        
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