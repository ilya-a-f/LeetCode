public class Solution
{
    public int MinLengthAfterRemovals(IList<int> nums)
    {
        var index = nums.Count / 2 - 1;
        var result = nums.Count;

        for (var i = 0; i < nums.Count / 2; i++)
        {
            //Console.WriteLine($"i={i} index={index}");
            index = FindIndex(nums, nums[i], index + 1);

            if (index == -1)
                break;
            result -= 2;          
        }

        return result;
    }

    public int FindIndex(IList<int> nums, int target, int from)
    {
        //Console.WriteLine($"find target={target} from={from}");
        var left = from;
        var right = nums.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            if (nums[mid] > target)
                right = mid;
            else
                left = mid + 1;
        }

        var res = left == nums.Count ? -1 : left;
        //Console.WriteLine($"Result = {res}");
        return res;
    }
}