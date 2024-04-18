public class Solution
{
    public int FindTheDistanceValue(int[] arr1, int[] arr2, int d)
    {
        var result = 0;
        Array.Sort(arr2);

        foreach (var n1 in arr1)
        {
            var start = Array.BinarySearch(arr2, n1 - d);
            var finish = Array.BinarySearch(arr2, n1 + d + 1);
            start = start < 0 ? ~start : start;
            finish = finish < 0 ? ~finish : finish;
            result += start == finish ? 1 : 0;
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
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left;
    }
}