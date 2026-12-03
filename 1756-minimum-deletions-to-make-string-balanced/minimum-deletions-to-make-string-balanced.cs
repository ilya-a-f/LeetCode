public class Solution
{
    public int MinimumDeletions(string s)
    {
        var rightA = s.Count('a');
        var rightB = s.Count('b');
        var leftA = 0;
        var leftB = 0;
        var result = Math.Min(rightA, rightB);

        foreach (var c in s)
        {
            leftA  += c == 'a' ? 1 : 0;
            leftB  += c == 'b' ? 1 : 0;
            rightA -= c == 'a' ? 1 : 0;
            rightB -= c == 'b' ? 1 : 0;
            var deletions = leftB + rightA;
            result = Math.Min(result, deletions);
        }

        return result;
    }
}