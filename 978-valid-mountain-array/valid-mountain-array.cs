public class Solution
{
    public bool ValidMountainArray(int[] arr)
    {
        var i1 = Scan(arr);
        Array.Reverse(arr);
        var i2 = Scan(arr);
        return arr.Length >= 3 && i1 == arr.Length - i2 - 1;
    }

    public int Scan(int[] arr)
    {       
        for (var i = 0; i < arr.Length - 1; i++)
            if (arr[i] >= arr[i + 1])
                return i;

        return arr.Length;
    }
}