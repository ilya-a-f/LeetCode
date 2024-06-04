public class Solution
{
    public int CountPairs(IList<int> nums, int target)
    {
        var result = 0;
        nums = nums.Order().ToList();
        //Console.WriteLine(string.Join(",", nums));
        
        for (var i = 0; i < nums.Count; i++)
        {
            var j = BinarySearch(nums, i + 1, num => nums[i] + num >= target);
            //Console.WriteLine($"i={i} ({nums[i]}) j={j} res={j - i}");
            result += j - i - 1;
        }

        return result;
    }

    public int BinarySearch(IList<int> arr, int start, Predicate<int> predicate)
    {
        var left = start;
        var right = arr.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(arr[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}