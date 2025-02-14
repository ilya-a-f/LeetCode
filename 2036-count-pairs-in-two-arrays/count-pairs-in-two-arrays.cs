public class Solution
{
    public long CountPairs(int[] nums1, int[] nums2)
    {
        var result = 0L;
        var diff = nums1.Zip(nums2, (a, b) => a - b).Order().ToList();
        //Console.WriteLine(string.Join(",", diff));

        for (var i = 0; i < nums1.Length; i++)
        {
            var index = BinarySearch(diff, i + 1, j => diff[i] + diff[j] > 0);
            //Console.WriteLine($"i={i} index={index} d1={diff[i]} df={(index < nums1.Length ? diff[index] : int.MaxValue)}");
            result += nums1.Length - index;
        }

        return result;
    }

    int BinarySearch(List<int> arr, int start, Predicate<int> predicate)
    {
        var left = start;
        var right = arr.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            //Console.WriteLine($"left={left} right={right} mid={mid} arr={arr[mid]} predicate={predicate(arr[mid])}");

            if (predicate(mid))
                right = mid;
            else
                left = mid + 1;                
        }

        return left;
    }
}