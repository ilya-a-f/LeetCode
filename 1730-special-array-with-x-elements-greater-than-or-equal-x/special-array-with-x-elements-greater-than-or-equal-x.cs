public class Solution
{
    public int SpecialArray(int[] nums)
    {
        Array.Sort(nums);
        Array.Reverse(nums);

/*
        Console.WriteLine(string.Join(", ", nums));

        for (var i = 0; i < nums.Length; i++)
        {
            var x = i + 1;
            var predicate = nums[i] < x;
            Console.WriteLine($"i={i} x={x} num={nums[i]} predicate={predicate}");
        }
*/

        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var x = nums.Length - mid;
            var predicate = nums[mid] >= x;

            if (mid < nums[mid])
                left = mid + 1;
            else
                right = mid;

        }

        if (left < nums.Length && left == nums[left])
            return -1;
        else
            return left;


/*
        var x = nums.Length - left;
        if (x != 0 && nums[^x] >= x)
            return x;
        */
        return -1;
//        return nums[^x] >= x ? x : -1;
    }
}