public class Solution
{
    public string[] AssignUmbrella(int[] rain)
    {
        var n = rain.Length;
        var answer = new string[n];
        var (countA, countB) = (0, 0);

        for (var i = 0; i < n; i++)
        {
            if (rain[i] == 0)
            {
                answer[i] = "None";
                continue;
            }

            if (i + 1 < n &&
                rain[i + 1] == 1 &&
                countA <= countB)
            {
                answer[i] = "Alice";
                countA += 1;
            }
            else
            {
                answer[i] = "Bob";
                countB += 1;
            }
        }

        return answer;
    }
}