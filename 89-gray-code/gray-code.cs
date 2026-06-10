public class Solution
{
    public IList<int> GrayCode(int n)
    {
        var len = 1 << n;
        var result = new int[len];
        var used = new BitArray(len);
        TryNext(index: 0, num: 0);
        return result;

        bool TryNext(int index, int num)
        {
            if (used[num])
                return false;

            used[num] = true;
            result[index] = num;

            if (index + 1 == len)
            {
                var xor = result[0] ^ result[^1];
                return int.PopCount(xor) == 1;
            }

            for (var i = 0; i < n; i++)
            {
                if (TryNext(index + 1, num ^ 1 << i))
                    return true;
            }

            return false;
        }
    }
}