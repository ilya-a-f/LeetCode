public class Solution
{
    public int ReinitializePermutation(int n)
    {
        var init = new int[n];

        for (var i = 0; i < n; i++)
            init[i] = i;

        var perm = init.ToArray();
        var result = 0;

        do
        {
            result += 1;
            var arr = new int[n];

            for (var i = 0; i < n; i++)
            {
                if (i % 2 == 0)
                    arr[i] = perm[i / 2];
                
                if (i % 2 == 1)
                    arr[i] = perm[n / 2 + (i - 1) / 2];
            }

            perm = arr;
        } while (!perm.SequenceEqual(init));

        return result;
    }
}