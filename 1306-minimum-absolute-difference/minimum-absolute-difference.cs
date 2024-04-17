public class Solution
{
    public IList<IList<int>> MinimumAbsDifference(int[] arr)
    {
        Array.Sort(arr);

        var minDiff = int.MaxValue;
        var result = new List<IList<int>>();

        for (var i = 0; i < arr.Length - 1; i++)
        {
            var diff = arr[i + 1] - arr[i];

            if (diff < minDiff)
            {
                result.Clear();
                minDiff = diff;
            }

            if (diff == minDiff)
            {
                result.Add([arr[i], arr[i + 1]]);
            }
        }

        return result;
    }
}