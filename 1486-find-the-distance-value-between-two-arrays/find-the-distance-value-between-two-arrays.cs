public class Solution
{
    public int FindTheDistanceValue(int[] arr1, int[] arr2, int d)
    {
        Array.Sort(arr1);
        Array.Sort(arr2);

        var result = 0;
        foreach (var num in arr1)
            if (Math.Abs(num - FindClosest(arr2, num)) > d)
                result += 1;

        return result;
    }

    public int FindClosest(int[] arr, int num)
    {
        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (arr[mid] >= num)
                right = mid;
            else
                left = mid + 1;
        }

        var num1 = left > 0 ? arr[left - 1] : arr[left];
        var num2 = left == arr.Length ? arr[left - 1] : arr[left];
        return num - num1 < num2 - num ? num1 : num2;
    }
}