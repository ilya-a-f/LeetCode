public class Solution
{
    public int ReinitializePermutation(int n)
    {
        var result = 0;
        Span<int> arr  = stackalloc int[n];
        Span<int> init = stackalloc int[n];
        Span<int> perm = stackalloc int[n];

        for (var i = 0; i < n; i++)
            init[i] = perm[i] = i;

        do
        {
            for (var i = 0; i < n; i++)
            {
                if (i % 2 == 0)
                    arr[i] = perm[i / 2];

                if (i % 2 == 1)
                    arr[i] = perm[n / 2 + (i - 1) / 2];
            }

            result += 1;
            arr.CopyTo(perm);
        } while (!perm.SequenceEqual(init));

        return result;
    }
}