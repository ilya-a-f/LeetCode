public class Solution
{
    public long MinSumSquareDiff(int[] nums1, int[] nums2, int k1, int k2)
    {
        var diffs = nums1.Zip(nums2, (a, b) => Math.Abs(a - b))
            .OrderDescending()
            .ToArray();

        var result = 0L;
        var k = (long)k1 + k2;
        var maxDiff = FindMaxDiff();
        var pq = new PriorityQueue<int, int>(diffs.Select(d => (d, -d)));

        while (pq.TryDequeue(out var diff, out var _))
        {
            if (diff > maxDiff)
            {
                k -= diff - maxDiff;
                pq.Enqueue(maxDiff, -maxDiff);
            }
            else if (k > 0 && diff > 0)
            {
                k -= 1;
                diff -= 1;
                if (diff != 0)
                    pq.Enqueue(diff, -diff);
            }
            else
            {
                result += 1L * diff * diff;
            }
        }

        return result;

        int FindMaxDiff()
        {
            var left = 0;
            var right = int.MaxValue;

            while (left < right)
            {
                var budget = k1 + k2;
                var isPossible = true;
                var mid = left + (right - left) / 2;

                foreach (var diff in diffs)
                {
                    budget -= Math.Max(0, diff - mid);
                    isPossible &= budget >= 0;
                    if (!isPossible)
                        break;
                }

                if (isPossible)
                    right = mid;
                else
                    left = mid + 1;
            }

            return left;
        }
    }
}