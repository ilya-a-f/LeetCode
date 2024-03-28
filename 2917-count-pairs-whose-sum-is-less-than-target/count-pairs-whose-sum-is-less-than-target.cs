public class Solution
{
    public int CountPairs(IList<int> nums, int target)
    {
        var arr = nums.Order().ToArray();
        var left = 0;
        var right = arr.Length - 1;
        var result = 0;
        //Console.WriteLine(string.Join(", ", arr));

        while (left < right)
        {
            //Console.WriteLine($"{left}:{right} = {arr[left] + arr[right] < target} ({right - left})");
            var sum = arr[left] + arr[right];

            if (sum < target)
            {
                result += right - left;
                left += 1;
            }
            else
            {
                right -= 1;
            }
        }

        return result;
    }
}