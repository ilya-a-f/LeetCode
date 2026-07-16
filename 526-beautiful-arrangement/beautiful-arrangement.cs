public class Solution
{
    public int CountArrangement(int n)
    {
        var used = new bool[n + 1];
        return Count(index: 1);

        int Count(int index)
        {
            if (index == n + 1)
                return 1;

            var count = 0;

            for (var num = 1; num <= n; num++)
            {
                if (used[num])
                    continue;

                if (num % index == 0 || index % num == 0)
                {
                    used[num] = true;
                    count += Count(index + 1);
                    used[num] = false;
                }
            }

            return count;
        }
    }
}