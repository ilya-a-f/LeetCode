public class Solution
{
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
                var sourceUnits = result[sourceUnit];
                var targetUnits = 1L * sourceUnits * conversionFactor;
                result[targetUnit] = (int)(targetUnits % 1_000_000_007);
                queue.Enqueue(targetUnit);
            }
        }

        return result;
    }
}