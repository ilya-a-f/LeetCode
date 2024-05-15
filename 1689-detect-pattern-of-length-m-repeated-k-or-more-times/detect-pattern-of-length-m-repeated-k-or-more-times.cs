public class Solution
{
    public bool ContainsPattern(int[] arr, int m, int k)
    {
        var maxLength = 0;
        var curLength = 0;

        for (var i = m; i < arr.Length; i++)
        {
            curLength = arr[i] == arr[i - m] ? curLength + 1 : 0;
            maxLength = Math.Max(maxLength, curLength);
        }

        //Console.WriteLine(maxLength);

        return maxLength / m + 1 >= k;
    }
}