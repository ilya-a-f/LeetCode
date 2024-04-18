public class Solution
{
    public int FindTheDistanceValue(int[] arr1, int[] arr2, int d)
    {
        Array.Sort(arr1);
        Array.Sort(arr2);

        Console.WriteLine(string.Join(", ", arr2));

        var result = 0;
        foreach (var n in arr1)
        {
            var i1 = FindIndex(arr2, a => a >= n - d);
            var i2 = FindIndex(arr2, a => a > n + d);
            //Console.WriteLine($"n={n} n-d={n-d} n+d={n+d} i1={i1} i2={i2} res={i1==i2}");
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