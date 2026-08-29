public class Solution
{
    public string[] LargestString(int[] nums)
    {
        return Array.ConvertAll(nums, num =>
        {
            var buf = new StringBuilder();

            while (num > 0)
            {
                var h = int.Log2(num);
                h = Math.Min(h, 'z' - 'a');
                buf.Append((char)('a' + h));
                num -= 1 << h;
            }

            return buf.ToString();
        });
    }
}