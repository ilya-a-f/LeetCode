public class Solution
{
    public IList<int> MinSubsequence(int[] nums)
    {
        var sum = nums.Sum() / 2;
        return nums.OrderDescending().TakeWhile(num => 
        {
            var res = sum >= 0;
            sum -= num;
            //Console.WriteLine($"num={num} sum={sum}");
            return res;

        })
        .ToList();
    }
}