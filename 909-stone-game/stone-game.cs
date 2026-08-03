public class Solution
{
    public bool StoneGame(int[] piles) => true;
    /*
    {
        var cache = new Dictionary<(int, int, int, int), bool>();
        return Dfs(0, 0, 0, 0);

        bool Dfs(int left, int right, int alice, int bob)
        {
            var key = (left, right, alice, bob);

            if (cache.TryGetValue(key, out var res))
                return res;
            
            if (left + right == piles.Length)
                return cache[key] = alice > bob;

            var op1 = Dfs(left + 1, right, bob, alice + piles[left]);
            var op2 = Dfs(left, right + 1, bob, alice + piles[^++right]);
            return cache[key] = op1 || op2;
        }
    }
    */
}