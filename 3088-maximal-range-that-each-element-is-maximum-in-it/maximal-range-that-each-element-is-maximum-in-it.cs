public class Solution
{
    public int[] MaximumLengthOfRanges(int[] nums)
    {
        var n = nums.Length;
        var left = new Stack<(int Num, int Index)>();
        var right = new Stack<(int Num, int Index)>();
        var result = new int[n];

        left.Push((int.MaxValue, 0));
        right.Push((int.MaxValue, n));

        for (int i = 0; i < n; i++)
        {
            var j = n - i - 1;

            while (left.Peek().Num < nums[i])
                left.Pop();
            
            while (right.Peek().Num < nums[j])
                right.Pop();
            
            result[i] -= left.Peek().Index;
            result[j] += right.Peek().Index;

            left.Push((nums[i], i + 1));
            right.Push((nums[j], j));
        }    

        return result;        
    }
}