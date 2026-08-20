public class Solution
{
    public int MinOperations(string s1, string s2)
    {
        var n = s1.Length;

        if (n == 1)
            return s2[0] - s1[0];

        var curr = s1[0];
        var operations = 0;

        for (var i = 0; i < n - 1; i++)
            operations += Transform(ref curr, s2[i], s1[i + 1]);

        // Resolve the final position, then revalidate the previous one.
        operations += Transform(ref curr, s2[n - 1], s2[n - 2]);
        operations += Transform(ref curr, s2[n - 2], s2[n - 1]);

        return operations;
    }

    int Transform(ref char curr, char target, char neighbor)
    {
        if (curr == target)
        {
            curr = neighbor; // Next state simply becomes the untouched neighbor.
            return 0;
        }

        if (curr == '0')
        {
            curr = neighbor; // 0 -> 1 always costs one flip.
            return 1;
        }

        curr = '0'; // 1 -> 0 must use the pair operation.
        return neighbor == '1' ? 1 : 2; // If neighbor is 0, flip it first.
    }
}