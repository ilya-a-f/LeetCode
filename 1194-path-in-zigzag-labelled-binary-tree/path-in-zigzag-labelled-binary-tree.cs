public class Solution
{
    public IList<int> PathInZigZagTree(int label)
    {
        var row = int.Log2(label);
        var result = new int[row + 1];
        var node = result[0] = 1;

        // label in reversed row
        if (int.IsOddInteger(row))
            label ^= (1 << row) - 1;

        for (int i = 1; i <= row; i++)
        {
            var bit = label >> (row - i) & 1;
            node = node << 1 | bit;
            result[i] = node;

            // current row is reversed
            if (int.IsOddInteger(i))
                result[i] ^= (1 << i) - 1;
        }

        return result;
    }
}