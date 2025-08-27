public class Solution
 {
    public int[] ProcessQueries(int[] queries, int m)
    {
        var permutation = Enumerable.Range(1, m).ToArray();
        var result = new int[queries.Length];
        
        for (var qq = 0; qq < queries.Length; qq++)
        {
            if (permutation[0] == queries[qq])
            {
                result[qq] = 0;
                continue;
            }

            (var tmp, permutation[0]) = (permutation[0], queries[qq]);

            for (var i = 1; i < permutation.Length; i++)
            {
                (permutation[i], tmp) = (tmp, permutation[i]);
                if (tmp == queries[qq])
                {
                    result[qq] = i;
                    break;
                }
            }
        }

        return result;
    }
}