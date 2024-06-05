public class Solution
{
    public int MinOperations(int[] nums, int x)
    {
        var sum = 0L;
        var prefix = Array.ConvertAll(nums, num => sum += num);

        //Console.WriteLine("[" + string.Join(",", prefix) + "]");

        var result = int.MinValue;
        var subsum = prefix[^1] - x;
        //Console.WriteLine($"subsum={subsum}");
        if (subsum == 0)
            return nums.Length;

        for (var i = 0; i < nums.Length; i++)
        {
            var target = subsum + prefix.ElementAtOrDefault(i - 1);
            var j = Array.BinarySearch(prefix, i, nums.Length - i, target);
            //Console.WriteLine($"j={(j < 0 ? "not found" : "    found")}({(j < 0 ? ~j : j)})");

            if (j >= 0)
            {
                var len = j - i + 1;
                //Console.WriteLine($"i={i} target={target} j={j} len={len}");
                result = Math.Max(result, len);
            }
        }

        return result == int.MinValue ? -1 : nums.Length - result;
    }
}