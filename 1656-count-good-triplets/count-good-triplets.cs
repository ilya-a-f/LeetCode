public class Solution
{
    public int CountGoodTriplets(int[] arr, int a, int b, int c)
    {
        var result = 0;

        for (var i = 0; i < arr.Length; i++)
        for (var j = i + 1; j < arr.Length; j++)
        {
            if (Math.Abs(arr[i] - arr[j]) > a)
                continue;
            
            for (var k = j + 1; k < arr.Length; k++)
            {            
                if (Math.Abs(arr[j] - arr[k]) <= b &&
                    Math.Abs(arr[i] - arr[k]) <= c)
                    result += 1;
            }
        }

        return result;
    }
}