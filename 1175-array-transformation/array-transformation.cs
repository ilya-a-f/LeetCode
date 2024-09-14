public class Solution
{
    public IList<int> TransformArray(int[] arr)
    {
        var flag = true;

        while (flag)
        {
            flag = false;
            var prev = arr[0];

            for (var i = 1; i < arr.Length - 1; i++)
            {
                var curr = arr[i];

                if (arr[i] < prev && arr[i] < arr[i + 1])
                {
                    arr[i]++;
                    flag = true;
                }
                else if (arr[i] > prev && arr[i] > arr[i + 1])
                {
                    arr[i]--;
                    flag = true;
                }

                prev = curr;
            }
        }

        return arr;                
    }
}