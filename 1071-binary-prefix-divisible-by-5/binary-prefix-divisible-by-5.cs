public class Solution
{
    public IList<bool> PrefixesDivBy5(int[] nums)
    {
        var answer = new bool[nums.Length];
        var x = BigInteger.Zero;

        for (var i = 0; i < nums.Length; i++)
        {
            x <<= 1;
            x += nums[i];
            answer[i] = x % 5 == 0;                        
        }

        return answer;        
    }
}