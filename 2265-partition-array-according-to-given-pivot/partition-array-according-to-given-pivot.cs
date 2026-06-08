public class Solution
{
    public int[] PivotArray(int[] nums, int pivot)
    {
        var index = 0;
        var n = nums.Length;
        var result = new int[n];
        Copy(num => num < pivot);
        Copy(num => num == pivot);
        Copy(num => num > pivot);

        return result;

        void Copy(Predicate<int> predicate)
        {
            for (var i = 0; i < nums.Length; i++)
            {
                var num = nums[i];

                if (predicate(num))
                    result[index++] = num;
            }
        }
    }
}