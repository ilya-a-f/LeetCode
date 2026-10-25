public class Solution
{
    public int PathSum(int[] nums)
    {
        var result = 0;
        var dict = nums.ToDictionary(num => num / 10, num => num % 10);
        PathSumDfs(depth: 1, pos: 1, sum: 0);
        return result;

        bool PathSumDfs(int depth, int pos, int sum)
        {
            var key = depth * 10 + pos;
            if (!dict.ContainsKey(key))
            {
                return false;
            }

            sum += dict[key];
            var hasLeft = PathSumDfs(depth + 1, pos * 2 - 1, sum);
            var hasRight = PathSumDfs(depth + 1, pos * 2, sum);
            result += (!hasLeft && !hasRight) ? sum : 0;
            return true;
        }
    }
}