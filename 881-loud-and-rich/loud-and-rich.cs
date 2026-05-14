public class Solution
{
    public int[] LoudAndRich(int[][] richer, int[] quiet)
    {
        var n = quiet.Length;
        var adj = BuildAdjacencyArr();
        var answer = new int[n];
        Array.Fill(answer, -1);

        for (var i = 0; i < n; i++)
            answer[i] = Dfs(i);

        return answer;

        int Dfs(int person)
        {
            if (answer[person] != -1)
                return answer[person];

            var result = person;

            foreach (var next in adj[person])
            {
                var candidate = answer[next];
                if (candidate == -1)
                    candidate = Dfs(next);

                if (quiet[result] > quiet[candidate])
                    result = candidate;
            }

            return answer[person] = result;
        }

        int[][] BuildAdjacencyArr()
        {
            var arr = new int[n][];
            var degree = new int[n];

            foreach (var r in richer)
            {
                var a = r[0];
                var b = r[1];
                degree[b] += 1;
            }

            for (var i = 0; i < n; i++)
            {
                arr[i] = new int[degree[i]];
            }

            Array.Clear(degree);

            foreach (var r in richer)
            {
                var a = r[0];
                var b = r[1];
                var index = degree[b]++;
                arr[b][index] = a;
            }

            return arr;
        }
    }
}