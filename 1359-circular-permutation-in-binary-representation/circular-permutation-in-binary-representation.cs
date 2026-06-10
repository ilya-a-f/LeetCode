public class Solution
{
    public IList<int> CircularPermutation(int n, int start)
    {
        var count = 1 << n;
        var used = new bool[count];
        var result = new int[count];

        if (!Try(index: 0, num: start))
            throw new Exception("Task failed");

        return result;

        bool Try(int index, int num)
        {
            if (used[num])
                return false;

            used[num] = true;
            result[index] = num;

            if (index + 1 == count)
            {
                var xor = result[0] ^ result[^1];
                return int.PopCount(xor) == 1;
            }

            for (var i = 0; i < n; i++)
            {
                var next = num ^ (1 << i);
                if (Try(index + 1, next))
                    return true;
            }

            used[num] = false;
            return false;
        }
    }
}