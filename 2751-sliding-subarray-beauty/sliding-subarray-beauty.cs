public class Solution
{
    public int[] GetSubarrayBeauty(int[] nums, int k, int x)
    {
        var window = new Window(x);
        var result = new int[nums.Length - k + 1];

        for (var i = 0; i < nums.Length; i++)
        {
            window.Expand(nums[i]);

            if (i - k >= 0)
                window.Shrink(nums[i - k]);

            if (i - k + 1 >= 0)
                result[i - k + 1] = window.GetBeauty();
        }

        return result;
    }
}

public class Window(int x)
{
    int windowCount = 0;
    SortedList<int, int> sorted = new();

    public void Expand(int num)
    {
        if (int.IsNegative(num))
        {
            windowCount += 1;
            var index = sorted.IndexOfKey(num);
            if (index >= 0)
                sorted[num] += 1;
            else
                sorted[num] = 1;
        }
    }

    public void Shrink(int num)
    {
        if (int.IsNegative(num))
        {
            windowCount -= 1;
            sorted[num] -= 1;
        }
    }

    public int GetBeauty()
    {
        if (windowCount < x)
            return 0;

        for (int i = 0, count = 0; i < sorted.Count; i++)
        {
            count += sorted.GetValueAtIndex(i);
            if (count >= x)
                return sorted.GetKeyAtIndex(i);
        }

        throw new Exception("Unreachable code");
    }
}