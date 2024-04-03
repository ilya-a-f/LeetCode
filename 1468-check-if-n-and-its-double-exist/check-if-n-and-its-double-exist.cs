public class Solution
{
    public bool CheckIfExist(int[] arr)
    {
        Array.Sort(arr);
        return arr.Any(a =>
        {
            var i = Find(a * 2, arr);
            return
                i < arr.Length && arr[i] == a * 2 &&
                (
                    a != 0 || (a == 0) && (i + 1) < arr.Length && arr[i + 1] == 0
                );
        });
    }

    public int Find(int target, int[] arr)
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
}