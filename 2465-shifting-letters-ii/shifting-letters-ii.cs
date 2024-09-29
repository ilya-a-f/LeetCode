public class Solution
{
    const int size = 'z' - 'a' + 1;

    public string ShiftingLetters(string s, int[][] shifts)
    {
        var arr = new int[s.Length + 1];

        foreach (var shift in shifts)
        {
            var start = shift[0];
            var end = shift[1];
            var direction = shift[2];

            arr[start] += (direction == 1 ? 1 : -1);
            arr[end + 1] += (direction == 1 ? -1 : 1);
        }

        var result = s.ToCharArray();
        var current = 0;

        for (var i = 0; i < s.Length; i++)
        {
            current += arr[i];
            var c = s[i] - 'a' + size + current % size;
            result[i] = (char)(c % size + 'a');
        }

        return new string(result);
    }
}