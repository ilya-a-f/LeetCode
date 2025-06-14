public class Solution
{
    public IList<int> ArraysIntersection(int[] arr1, int[] arr2, int[] arr3)
    {
        var (i1, i2, i3) = (0, 0, 0);
        var result = new List<int>();

        while (i1 < arr1.Length
            && i2 < arr2.Length
            && i3 < arr3.Length)
        {
            if (arr1[i1] == arr2[i2] &&
                arr1[i1] == arr3[i3])
                result.Add(arr1[i1]);

            var min = int.MaxValue;
            min = int.Min(arr1[i1], min);
            min = int.Min(arr2[i2], min);
            min = int.Min(arr3[i3], min);

            i1 += arr1[i1] == min ? 1 : 0;
            i2 += arr2[i2] == min ? 1 : 0;
            i3 += arr3[i3] == min ? 1 : 0;
        }

        return result;
    }
}