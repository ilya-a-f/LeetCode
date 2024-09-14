public class Solution
{
    public IList<int> TransformArray(int[] arr)
    {
        var changed = true;

        while (changed)
        {
            changed = false;
            var prev = arr[0];

            for (var i = 1; i < arr.Length - 1; i++)
            {
                var curr = arr[i];

                if (arr[i] < prev && arr[i] < arr[i + 1])
                {
                    arr[i]++;
                    changed = true;
                }
                
                if (arr[i] > prev && arr[i] > arr[i + 1])
                {
                    arr[i]--;
                    changed = true;
                }

                prev = curr;
            }
        }

        return arr;                
    }
}