public class Solution
{
    public int FixedPoint(int[] arr)
    {
        var left = 0;
        var right = arr.Length - 2;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (arr[mid] >= mid)
                right = mid - 1;
            else
                left = mid + 1;
                
        }
        Console.WriteLine(left);

        return arr[left] == left ? left : -1;
    }
}