public class Solution
{
    public string[] LargestString(int[] nums)
    {
        return Array.ConvertAll(nums, num =>
        {
            var res = string.Empty;

            while (num > 0)
            {
                var h = int.Log2(num);
                h = Math.Min(h, 'z' - 'a');
                res += (char)('a' + h);
                num -= 1 << h;
            }

            return res;
        });
    }
}