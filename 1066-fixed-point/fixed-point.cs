public class Solution
{
    public int FixedPoint(int[] arr)
    {
        for (var i = 0; i < arr.Length; i++)
            if (arr[i] == i)
                return i;

        return -1;
    }
}