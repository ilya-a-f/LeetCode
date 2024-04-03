public class Solution
{
    public bool CheckIfExist(int[] arr)
    {
        Array.Sort(arr);
        return arr.Count(a => a == 0) > 1 ||
            arr.Any(a => a != 0 && CheckTarget(arr, a * 2));
    }

    public bool CheckTarget(int[] arr, int target)
    {
        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            if (arr[mid] < target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid;
            }
        }

        return left < arr.Length && arr[left] == target;
    }
}