public class Solution
{
    public IList<int> GrayCode(int n)
    {
        var len = 1 << n;
        var result = new int[len];
        var used = new BitArray(len);
        used[0] = true;
        result[0] = 0;
        TryNext(index: 1);
        return result;

        bool TryNext(int index)
        {
            if (index == len)
            {
                var xor = result[0] ^ result[^1];
                return int.PopCount(xor) == 1;
            }

            for (var i = 0; i < n; i++)
            {
                var prev = result[index - 1];
                var next = prev ^ 1 << i;
                
                if (used[next])
                    continue;

                used[next] = true;
                result[index] = next;

                if (TryNext(index + 1))
                    return true;
            }

            return false;
        }
    }
}