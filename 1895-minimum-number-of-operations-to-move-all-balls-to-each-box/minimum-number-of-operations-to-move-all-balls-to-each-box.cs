public class Solution
{
    public int[] MinOperations(string boxes)
    {
        var n = boxes.Length;
        var result = new int[n];

        for (int i = 0, balls = 0, i_sum = 0; i < n; i++)
        {
            result[i] += i * balls - i_sum;
            balls += boxes[i] == '1' ? 1 : 0;
            i_sum += boxes[i] == '1' ? i : 0;
        }

        for (int j = n - 1, balls = 0, j_sum = 0; j >= 0; j--)
        {
            result[j] += j_sum - j * balls;
            balls += boxes[j] == '1' ? 1 : 0;
            j_sum += boxes[j] == '1' ? j : 0;
        }

        return result;
    }
}