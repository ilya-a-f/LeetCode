public class Solution
{
    public IList<int> PancakeSort(int[] arr)
    {
        var result = new List<int>();
        int n = arr.Length;

        // Maintain value -> index map for O(1) lookups instead of repeated O(n) IndexOf scans
        var pos = new int[n + 1];
        for (int i = 0; i < n; i++) pos[arr[i]] = i;

        var buffer = new int[n]; // scratch buffer to merge "reverse-to-front" + "reverse-whole" into a single O(len) pass

        for (int len = n; len >= 1; len--)
        {
            if (arr[len - 1] == len) continue; // already in place, skip (send-to-back optimization)

            int p = pos[len]; // O(1) lookup replacing span.IndexOf -> O(len)

            if (p != 0)
                result.Add(p + 1); // bring-to-front flip, omitted when value is already at index 0 (no-op flip)

            result.Add(len); // send-to-back flip

            // Closed-form of "reverse first p+1" then "reverse whole len" done in ONE pass instead of two:
            // new[i] = arr[len-1-i] for i in [0, suffixLen), new[i] = arr[i-suffixLen] for i in [suffixLen, len)
            int suffixLen = len - p - 1;
            for (int i = 0; i < suffixLen; i++)
                buffer[i] = arr[len - 1 - i];
            for (int i = suffixLen; i < len; i++)
                buffer[i] = arr[i - suffixLen];

            for (int i = 0; i < len; i++)
            {
                arr[i] = buffer[i];
                pos[arr[i]] = i; // keep position map synchronized with array mutation
            }
        }

        return result;
    }
}