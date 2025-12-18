public class Solution
{
    public const int Modulo = 1_000_000_007;

    public int[] BaseUnitConversions(int[][] conversions)
    {
        var dict = conversions.ToLookup(c => c[0]);
        var n = conversions.Length + 1;
        var queue = new Queue<int>();
        var result = new int[n];
        queue.Enqueue(0);
        result[0] = 1;

        while (queue.TryDequeue(out var sourceUnit))
        {
            foreach (var conversion in dict[sourceUnit])
            {
                var targetUnit = conversion[1];
                var conversionFactor = conversion[2];
                var sourceNumber = result[sourceUnit];
                var targetNumber = 1L * sourceNumber * conversionFactor;
                result[targetUnit] = (int)(targetNumber % Modulo);
                queue.Enqueue(targetUnit);
            }
        }

        return result;
    }
}