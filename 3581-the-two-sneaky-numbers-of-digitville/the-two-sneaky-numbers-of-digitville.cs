public class Solution
{
    public int[] GetSneakyNumbers(int[] nums)
    {
        for (var i = 0; i < nums.Length;)
        {
            var pos = nums[i];
            //Console.WriteLine($"i={i} num/pos={nums[i]}");

            if (nums[i] == nums[pos])
                i++;
            else
                Swap(ref nums[i], ref nums[pos]);
            
            //var str = string.Join(",", nums);
            //Console.WriteLine($"after [{str}]");
        }

        return [nums[^1], nums[^2]];

        void Swap(ref int a, ref int b)
        {
            var temp = b;
            b = a;
            a = temp;
        }
    }
}