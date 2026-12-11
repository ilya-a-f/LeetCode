public class Solution
{
    public int MinDistance(string word1, string word2)
    {
        var cache = new Dictionary<(int, int), int>();
        return MinDistance(index1: 0, index2: 0);

        int MinDistance(int index1, int index2)
        {
            if (index1 == word1.Length)
                return word2.Length - index2;

            if (index2 == word2.Length)
                return word1.Length - index1;

            var key = (index1, index2);
            if (cache.TryGetValue(key, out var result))
                return result;

            if (word1[index1] == word2[index2])
                return cache[key] = MinDistance(index1 + 1, index2 + 1);

            var op1 = MinDistance(index1 + 1, index2) + 1;
            var op2 = MinDistance(index1, index2 + 1) + 1;
            return cache[key] = Math.Min(op1, op2);
        }
    }
}