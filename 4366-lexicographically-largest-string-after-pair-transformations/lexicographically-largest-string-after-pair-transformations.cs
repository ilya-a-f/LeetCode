public class Solution
{
    public string[] LargestString(int[] nums)
    {
        var buf = new StringBuilder();

        return Array.ConvertAll(nums, num =>
        {
            buf.Clear();

            while (num > 0)
            {
                var h = int.Log2(num);
                h = Math.Min(h, 'z' - 'a');
                buf.Append((char)(h + 'a'));
                num -= 1 << h;
            }

            return buf.ToString();
        });
    }
}