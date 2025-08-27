public class Solution
 {
    public int[] ProcessQueries(int[] queries, int m)
    {
        var permutation = Enumerable.Range(1, m).ToArray();
        return Array.ConvertAll(queries, q =>
        {
            if (permutation[0] == q)
                return 0;

            (var tmp, permutation[0]) = (permutation[0], q);           

            for (var i = 1; i < permutation.Length; i++)
            {
                (permutation[i], tmp) = (tmp, permutation[i]);
                if (tmp == q)
                    return i;
            }

            throw new Exception("");
        });
    }
}