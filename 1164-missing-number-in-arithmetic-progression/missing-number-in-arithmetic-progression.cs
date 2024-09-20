public class Solution
{
    public int MissingNumber(int[] arr)
    {
        var d = (arr[^1] - arr[0]) / arr.Length;
        var next = arr[0];       

        foreach (var a in arr)
        {
            if (a != next)
                break;
            
            next += d;
        }

        return next;
    }
}