public class Solution
{
    public bool CanThreePartsEqualSum(int[] arr)
    {
        for (var i = 1; i < arr.Length; i++)
            arr[i] += arr[i - 1];

        Console.WriteLine(string.Join(", ", arr));

        if (arr[^1] % 3 != 0)
            return false;

        var i1 = Array.IndexOf(arr, arr[^1] / 3);
        if (i1 == -1 || i1 == arr.Length - 1)
            return false;

        var i2 = Array.IndexOf(arr, arr[^1] * 2 / 3, i1 + 1);        
        if (i2 == -1 || i2 == arr.Length - 1)
            return false;

        return true;
    }
}