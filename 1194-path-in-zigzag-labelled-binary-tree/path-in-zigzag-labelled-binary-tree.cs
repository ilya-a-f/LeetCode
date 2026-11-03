public class Solution
{
    public IList<int> PathInZigZagTree(int label)
    {
        var log2 = int.Log2(label);

        if (int.IsOddInteger(log2))
            label ^= (1 << log2) - 1;

        var path = Convert.ToString(label, 2);
        var result = new List<int>([1]);
        var node = 1;
        var mask = 0;

        for (var i = 1; i < path.Length; i++)
        {
            var bit = path[i] - '0';
            node = node << 1 | bit;
            mask = mask << 1 | 1;
            result.Add(node);

            if (int.IsOddInteger(i))
                result[^1] ^= mask;
        }

        return result;
    }
}