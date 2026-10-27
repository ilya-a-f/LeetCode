public class Solution
{
    public int[] FindingUsersActiveMinutes(int[][] logs, int k)
    {
        var answer = new int[k];
        // user id -> unique minutes
        var dict = new Dictionary<int, HashSet<int>>();

        foreach (var log in logs)
        {
            var user = log[0];
            var time = log[1];

            if (!dict.TryGetValue(user, out var minutes))
                dict[user] = minutes = new();
            else
                answer[minutes.Count - 1]--;

            minutes.Add(time);
            answer[minutes.Count - 1]++;
        }

        return answer;
    }
}