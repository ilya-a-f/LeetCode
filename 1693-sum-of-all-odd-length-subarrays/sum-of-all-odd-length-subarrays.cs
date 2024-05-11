public class Solution
{
    public int SumOddLengthSubarrays(int[] arr)
    {
        var sum = 0;
        var result = 0;        
        var prefix = Array.ConvertAll(arr, a => sum += a);

        // Console.WriteLine(string.Join(", ", prefix));

        for (var i = 0; i < arr.Length; i++)
        for (var j = i; j < arr.Length; j++)
        {
            if (int.IsOddInteger(j - i + 1))
                result += arr[i..(j+1)].Sum();
        }

        return result;            
    }
}