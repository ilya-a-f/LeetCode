public class Solution
{
    public IList<int> ArraysIntersection(int[] arr1, int[] arr2, int[] arr3)
    {
        var result = new List<int>();
        int i1 = 0, i2 = 0, i3 = 0;

        while (i1 < arr1.Length && i2 < arr2.Length && i3 < arr3.Length)
        {
            if (arr1[i1] == arr2[i2] && arr2[i2] == arr3[i3])
                result.Add(arr1[i1]);


            var min = int.MaxValue;
            min = Math.Min(min, arr1[i1]);
            min = Math.Min(min, arr2[i2]);
            min = Math.Min(min, arr3[i3]);

            if (arr1[i1] == min)
                i1 += 1;
            
            if (arr2[i2] == min)
                i2 += 1;
            
            if (arr3[i3] == min)
                i3 += 1;
        }
        
        return result;        
    }
}