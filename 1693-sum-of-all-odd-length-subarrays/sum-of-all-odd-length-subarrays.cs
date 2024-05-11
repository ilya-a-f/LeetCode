public class Solution
{
    public int SumOddLengthSubarrays(int[] arr)
    {
        var sum = 0;
        var result = 0;

        for (var i = 0; i < arr.Length; i++, sum = 0)
        for (var j = i; j < arr.Length; j++)
        {
            sum += arr[j];

            if (int.IsOddInteger(j - i + 1))
                result += sum;
        }

        return result;
    }
}