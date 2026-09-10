public class Solution
{
    public int[] GetModifiedArray(int length, int[][] updates)
    {
        var arr = new int[length];

        foreach (var update in updates)
        {
            var startIdx = update[0];
            var endIdx = update[1];
            var inc = update[2];

            arr[startIdx] += inc;

            if (endIdx + 1 < length)
                arr[endIdx + 1] -= inc;
        }

        for (var i = 1; i < length; i++)
            arr[i] += arr[i - 1];

        return arr;        
    }
}