public class Solution
{
    public int MinOperations(int[] nums, int sum)
    {
        var operations = new SortedList<int, int>();
        var minOps = new int[sum + 1];
        Array.Fill(minOps, int.MaxValue);
        minOps[sum] = 0;

        foreach (var num in nums)
        {
            GetOperations(num);

            for (var s = 0; s <= sum; s++)
            {
                if (minOps[s] == int.MaxValue) continue;

                foreach (var (val, ops) in operations)
                {
                    if (s < val) break;

                    if (minOps[s - val] > minOps[s] + ops)
                        minOps[s - val] = minOps[s] + ops;
                }
            }
        }

        return minOps[0] != int.MaxValue ? minOps[0] : -1;

        void GetOperations(int num)
        {
            operations.Clear();

            for (var ops = 0; num > 0; num /= 2, ops++)
                TryAddMultiplications(num, ops);

            void TryAddMultiplications(int num, int ops)
            {
                while (num <= sum && operations.TryAdd(num, ops))
                {
                    num *= 2;
                    ops += 1;
                }
            }
        }
    } 
}