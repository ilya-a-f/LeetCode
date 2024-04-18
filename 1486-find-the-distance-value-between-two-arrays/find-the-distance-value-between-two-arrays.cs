public class Solution
{
    public int FindTheDistanceValue(int[] arr1, int[] arr2, int d)
    {
        var result = 0;
        Array.Sort(arr2);

        foreach (var a1 in arr1)
        {
            var i1 = FindIndex(arr2, a2 => a2 >= a1 - d);
            var i2 = FindIndex(arr2, a2 => a2 >  a1 + d);
            result += i1 == i2 ? 1 : 0;
        }

        return result;
    }

    public int FindIndex(int[] arr, Predicate<int> predicate)
    {
        var left = 0;
        var right = arr.Length;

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