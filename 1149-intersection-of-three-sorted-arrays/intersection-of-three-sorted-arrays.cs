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
            var min = int.Min(arr1[i1],
                int.Min(arr2[i2], arr3[i3]));

            if (arr1[i1] == min &&
                arr2[i2] == min &&
                arr3[i3] == min)
                result.Add(min);

            i1 += arr1[i1] == min ? 1 : 0;
            i2 += arr2[i2] == min ? 1 : 0;
            i3 += arr3[i3] == min ? 1 : 0;
        }

        return result;
    }
}