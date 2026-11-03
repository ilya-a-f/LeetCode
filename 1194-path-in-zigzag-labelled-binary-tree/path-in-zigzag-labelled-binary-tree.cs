public class Solution
{
    public IList<int> PathInZigZagTree(int label)
    {
        var node = 1;
        var mask = 0;
        var row = int.Log2(label);
        var result = new int[row + 1];
        result[0] = 1;

        if (int.IsOddInteger(row))
            label ^= (1 << row) - 1;

        for (int i = 1; i <= row; i++)
        {
            var bit = label >> (row - i) & 1;
            node = node << 1 | bit;
            mask = mask << 1 | 1;

            if (int.IsOddInteger(i))
                result[i] = node ^ mask;
            else
                result[i] = node;
        }

        return result;
    }
}