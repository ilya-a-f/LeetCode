public class Solution
{
    public int MinJumps(int[] arr)
    {
        var value2index = GetValueToIndexDict(arr);

        var currentIndexes = new HashSet<int>();
        var nextIndexes = new HashSet<int>();
        var nextNextIndexes = new HashSet<int>();
        var visitedValues = new HashSet<int>();

        var step = -1;
        MakeJump(0, visitedValues);

        while (nextIndexes.Any() || nextNextIndexes.Any())
        {
            step += 1;
            currentIndexes = nextIndexes;
            nextIndexes = nextNextIndexes;
            nextNextIndexes = new HashSet<int>();
            //Console.WriteLine($"step={step}, ci=[{h2s(currentIndexes)}], ni=[{h2s(nextIndexes)}], vv=[{h2s(visitedValues)}]");

            if (currentIndexes.Contains(arr.Length - 1))
            {
                return step;
            }

            var valuesOfCurrentStep = new HashSet<int>();
            foreach (var currentIndex in currentIndexes)
            {
                MakeJump(currentIndex - 1, valuesOfCurrentStep);
                MakeJump(currentIndex + 1, valuesOfCurrentStep);
            }
            visitedValues.UnionWith(valuesOfCurrentStep);
        }

        return int.MaxValue;

        void MakeJump(int nextIndex, HashSet<int> valuesOfCurrentStep)
        {
            if (nextIndex >= 0 && nextIndex < arr.Length)
            {
                var nextValue = arr[nextIndex];
                if (!visitedValues.Contains(nextValue))
                {
                    nextIndexes.Add(nextIndex);
                    valuesOfCurrentStep.Add(nextValue);
                    var indexesWithSameValue = value2index[nextValue].Where(i => i != nextIndex).ToHashSet();
                    nextNextIndexes.UnionWith(indexesWithSameValue);
                }
            }
        }

        string h2s(HashSet<int> h) => string.Join(", ", h.OrderBy(a => a));
    }


    private static IDictionary<int, int[]> GetValueToIndexDict(int[] arr) => arr
        .Select((a, i) => new { index = i, value = arr[i] })
        .GroupBy(a => a.value)
        .ToDictionary(g => g.Key, g => g.Select(a => a.index).ToArray());
}