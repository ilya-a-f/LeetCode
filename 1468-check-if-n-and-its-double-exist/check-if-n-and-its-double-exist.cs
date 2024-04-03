public class Solution
{
    public bool CheckIfExist(int[] arr)
    {
        Array.Sort(arr);
        return arr.Any(a =>
        {
            var target = a * 2;
            var index = FindIndex(arr, target);
            return CheckIndex(arr, target, index) &&
                (a != 0 || CheckIndex(arr, target, index + 1));
        });
    }

    public int FindIndex(int[] arr, int target)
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

        return left;
    }

    public bool CheckIndex(int[] arr, int target, int index)
    {
        return index < arr.Length && arr[index] == target;
    }
}