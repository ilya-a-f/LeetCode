public class Solution
{
    public bool CanThreePartsEqualSum(int[] arr)
    {
        for (var i = 1; i < arr.Length; i++)
            arr[i] += arr[i - 1];

        var i1 = 0;
        var i2 = 0;

        return arr[^1] % 3 == 0 &&
            (i1 = Array.IndexOf(arr, arr[^1] / 3)) != -1 &&
            (i2 = Array.IndexOf(arr, arr[^1] * 2 / 3, i1 + 1)) != -1 &&
            (i2 != arr.Length - 1);
    }
}