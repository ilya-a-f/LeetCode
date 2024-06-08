public class Solution
{
    public int LongestSquareStreak(int[] nums)
    {
        var result = -1;
        Array.Sort(nums);

        //Console.WriteLine(string.Join(", ", nums));

        for (var i = 0; i < nums.Length; i++)
        {
            //Console.WriteLine($"Starting at i={i} num={nums[i]}");
            var index = i;
            var streak = 1;

            while (1L * nums[index] * nums[index] < int.MaxValue)
            {
                var target = nums[index] * nums[index];
                index = Array.BinarySearch(nums, index + 1, nums.Length - index - 1, target);

                //Console.WriteLine($"Search tgt={target} found={index}");

                if (index >= 0)
                    result = Math.Max(result, ++streak);
                else
                    break;
            }
        }

        return result;
    }
}