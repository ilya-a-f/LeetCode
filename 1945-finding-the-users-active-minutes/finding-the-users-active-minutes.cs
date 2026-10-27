using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int[] FindingUsersActiveMinutes(int[][] logs, int k)
    {
        var answer = new int[k];
        var dict = new Dictionary<int, HashSet<int>>();

        foreach (var log in logs)
        {
            var id = log[0];
            var time = log[1];
            ref var minutes = ref GetValueRefOrAddDefault(dict, id, out _);
            minutes ??= new();

            if (minutes.Add(time))
            {
                var uam = minutes.Count;
                if (uam - 1 >= 0 && uam - 1 < k)
                answer[uam - 1] += 1;

                if (uam - 2 >= 0)
                    answer[uam - 2] -= 1;
            }
        }

        return answer;
    }
}