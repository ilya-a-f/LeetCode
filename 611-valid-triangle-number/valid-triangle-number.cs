public class Solution
{
    public int TriangleNumber(int[] nums)
    {
        var result = 0;
        Array.Sort(nums);

        for (var i = 0; i < nums.Length - 2; i++)
        for (var j = i + 1; j < nums.Length - 1; j++)
        {
            //Console.WriteLine($"Checking nums[{i}]={nums[i]} and nums[{j}]={nums[j]}");
            var index = BinarySearch(nums, j + 1, k => nums[k] >= nums[i] + nums[j]);
            var add = index - j - 1;
            //Console.WriteLine($"index={index} +result={add}");
            result += add;
        }

        return result;
    }

    int BinarySearch(int[] nums, int start, Predicate<int> predicate)
    {
        var left = start;
        var right = nums.Length - 1;
        
        //Console.WriteLine($"Search in {left}..{right}");

        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            if (predicate(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;
    }
}