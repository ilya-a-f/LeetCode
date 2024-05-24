public class Solution
{
    public int FindLengthOfShortestSubarray(int[] arr)
    {
        var prefix = new bool[arr.Length];
        var suffix = new bool[arr.Length];
        prefix[0] = suffix[^1] = true;

        for (var i = 1; i < arr.Length; i++)
        {
            var j = arr.Length - i - 1;
            prefix[i] = prefix[i - 1] && arr[i] >= arr[i - 1];
            suffix[j] = suffix[j + 1] && arr[j] <= arr[j + 1];
        }

        //Console.WriteLine(string.Join(", ", prefix));
        //Console.WriteLine(string.Join(", ", suffix));


        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            //Console.WriteLine($"Trying mid={mid}");
            var res = TryRemoveLength(mid);
            //Console.WriteLine($"Result mid={mid} res={res}");
            if (res)
                right = mid;
            else
                left = mid + 1;
        }

        return left;

        bool TryRemoveLength(int len)
        {
            if (prefix[arr.Length - len - 1] || suffix[len])
                return true;

            for (var i = 0; i < arr.Length - len - 1; i++)
            {
                var res = (prefix[i] && suffix[i + len + 1] && arr[i] <= arr[i + len + 1]);
                //Console.WriteLine($"i={i} res={res}");
                if (res)
                    return true;
            }

            return false;
        }

    }
}