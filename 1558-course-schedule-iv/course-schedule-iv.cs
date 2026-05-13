public class Solution
{
    public IList<bool> CheckIfPrerequisite(
        int numCourses, int[][] prerequisites, int[][] queries)
    {
        var closure = new HashSet<int>[numCourses];
        var result = new bool[queries.Length];
        var adj = BuildAdjacencyArr();

        for (var j = 0; j < queries.Length; j++)
        {
            var u = queries[j][0];
            var v = queries[j][1];

            var all = GetPrerequisitesAll(v);
            result[j] = all.Contains(u);
        }

        return result;

        HashSet<int> GetPrerequisitesAll(int course)
        {
            if (closure[course] == null)
            {
                closure[course] = new();

                foreach (var next in adj[course])
                {
                    closure[course].Add(next);
                    var all = GetPrerequisitesAll(next);
                    closure[course].UnionWith(all);
                }
            }

            return closure[course];
        }

        int[][] BuildAdjacencyArr()
        {
            var arr = new int[numCourses][];
            var degree = new int[numCourses];

            foreach (var pre in prerequisites)
            {
                var a = pre[0];
                var b = pre[1];
                degree[b]++;
            }

            for (var i = 0; i < numCourses; i++)
            {
                var n = degree[i];
                arr[i] = new int[n];
            }

            Array.Clear(degree);

            foreach (var pre in prerequisites)
            {
                var a = pre[0];
                var b = pre[1];
                var index = degree[b]++;
                arr[b][index] = a;
            }

            return arr;
        }
    }
}