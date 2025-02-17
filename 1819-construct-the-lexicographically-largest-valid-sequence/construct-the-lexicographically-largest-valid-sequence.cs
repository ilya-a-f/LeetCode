public class Solution
{
    public int[] ConstructDistancedSequence(int n)
    {
        var result = new int[2 * n - 1];
        var picked = new bool[n + 1];
        Search(i: 0);
        return result;

        bool Search(int i)
        {
            if (i == result.Length)
                return true;

            if (result[i] != 0)
                return Search(i + 1);

            var found = false;
            for (var val = n; val > 1 && !found; val--)
                found = TryValue(val, i, i + val);

            return found || TryValue(1, i, i);
        }

        bool TryValue(int val, int i, int j)
        {
            if (picked[val])
                return false;

            if (j >= result.Length || result[j] != 0)
                return false;

            result[i] = result[j] = val;
            picked[val] = true;

            if (Search(i + 1))
                return true;

            result[i] = result[j] = 0;
            picked[val] = false;
            return false;
        }
    }
}