public class Solution
{
    public long MinSumSquareDiff(int[] nums1, int[] nums2, int k1, int k2)
    {
        var diffs = nums1.Zip(nums2, (a, b) => Math.Abs(a - b))
            .OrderDescending()
            .ToArray();

        var maxDiff = FindMaxDiff();

        var result = 0L;
        long k = k1 + k2;
        var pq = new PriorityQueue<int, int>(diffs.Select(d => (d, -d)));

        while (pq.TryDequeue(out var elem, out var _))
        {
            if (elem > maxDiff)
            {
                k -= elem - maxDiff;
                pq.Enqueue(maxDiff, -maxDiff);
            }
            else if (k > 0 && elem > 0)
            {
                k -= 1;
                pq.Enqueue(elem - 1, 1 - elem);
            }
            else
            {
                result += 1L * elem * elem;
            }
        }

        return result;

        int FindMaxDiff()
        {
            var left = 0;
            var right = int.MaxValue;

            while (left < right)
            {
                var mid = left + (right - left) / 2;
                var isPossible = IsPossible(mid, k1 + k2);

                if (isPossible)
                    right = mid;
                else
                    left = mid + 1;
            }

            return left;
        }

        bool IsPossible(int maxDiff, long k)
        {
            foreach (var diff in diffs)
            {
                k -= Math.Max(0, diff - maxDiff);

                if (k < 0)
                    return false;
            }

            return true;
        }
    }
}