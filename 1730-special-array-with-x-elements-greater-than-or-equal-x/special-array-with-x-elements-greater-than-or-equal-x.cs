public class Solution
{
    public int SpecialArray(int[] nums)
    {
        Array.Sort(nums);
        Console.WriteLine(string.Join(", ", nums));

        var result = BinarySearch(0, nums.Length, x =>
        {
            var index = BinarySearch(0, nums.Length, i => nums[i] >= x);
            var count = nums.Length - index;
            // Console.WriteLine($"x={x} count={count} res={count <= x}");
            return count <= x;

        });

        return nums[^result] >= result ? result : -1;

/*
        for (var x = 0; x <= nums.Length + 1; x++)
        {
            var index = Array.BinarySearch(nums, x);
            index = index < 0 ? ~index : index;
            var count = nums.Length - index <= x;
            Console.WriteLine($"x={x} index={index} len={nums.Length - index} count={count}");
        }

        return 0;
        */
    }

    public int BinarySearch(int left, int right, Predicate<int> predicate)
    {
        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}