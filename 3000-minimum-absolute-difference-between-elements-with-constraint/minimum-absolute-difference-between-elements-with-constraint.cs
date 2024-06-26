public class Solution
{
    public int MinAbsoluteDifference(IList<int> nums, int x)
    {
        var result = int.MaxValue;
        var list = new List<int>();

        for (var i = x; i < nums.Count; i++)
        {
            var pos = list.BinarySearch(nums[i - x]);
            pos = pos < 0 ? ~pos : pos;
            list.Insert(pos, nums[i - x]);

            //Console.WriteLine($"i={i}, num={nums[i]} pos={pos}, [{string.Join(",", list)}]");


            var index = list.BinarySearch(nums[i]);
            var upperBound = Math.Abs(index + 1);
            var lowerBound = upperBound - 1;

            //Console.WriteLine($"index={index} lowerBound={lowerBound} upperBound={upperBound}");

            if (lowerBound >= 0)
            {
                var diff = Math.Abs(nums[i] - list[lowerBound]);
                result = Math.Min(result, diff);
            }

            if (upperBound < list.Count)
            {
                var diff = Math.Abs(nums[i] - list[upperBound]);
                result = Math.Min(result, diff);
            }

            //Console.WriteLine($"result={result}");
        }

        return result;
    }
}