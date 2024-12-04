/* The Knows API is defined in the parent class Relation.
      bool Knows(int a, int b); */

public class Solution : Relation
{
    public int FindCelebrity(int n)
    {
        var nums = new int[n];

        for (var a = 0; a < n; a++)
        for (var b = 0; b < n; b++)
        {
            if (a != b && Knows(a, b))
            {
                nums[a] -= 1;
                nums[b] += 1;
            }
        }

        for (var i = 0; i < n; i++)
        {
            if (nums[i] == n - 1)
            {
                return i;
            }
        }

        return -1;
    }
}