public class Solution
{
    public int ReinitializePermutation(int n)
    {
        var result = 0;
        var isInitial = true;
        Span<int> perm = stackalloc int[n];
        Span<int> arr  = stackalloc int[n];

        for (var i = 0; i < n; i++)
            perm[i] = i;

        do
        {
            result += 1;
            isInitial = true;

            for (var i = 0; i < n; i++)
            {
                if (i % 2 == 0)
                    arr[i] = perm[i / 2];

                if (i % 2 == 1)
                    arr[i] = perm[n / 2 + (i - 1) / 2];

                isInitial &= arr[i] == i;
            }

            arr.CopyTo(perm);
        } while (!isInitial);

        return result;
    }
}