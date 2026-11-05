public class Solution
{
    public int ReinitializePermutation(int n)
    {
        var result = 0;
        var isInitial = false;
        Span<int> arr = stackalloc int[n];
        Span<int> perm = stackalloc int[n];

        for (var i = 0; i < n; i++)
            arr[i] = i;

        while (!isInitial)
        {
            result += 1;
            arr.CopyTo(perm);
            isInitial = true;

            for (var i = 0; i < n; i++)
            {
                if (i % 2 == 0)
                    arr[i] = perm[i / 2];

                if (i % 2 == 1)
                    arr[i] = perm[n / 2 + (i - 1) / 2];

                isInitial &= arr[i] == i;
            }
        }

        return result;
    }
}