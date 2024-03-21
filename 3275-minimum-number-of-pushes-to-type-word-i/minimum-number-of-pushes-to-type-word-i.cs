public class Solution {
    public int MinimumPushes(string word)
    {
        var result = 0;
        var count = word.Distinct().Count();
        var num = 1;

        while (count > 0)
        {
            result += (count >= 8 ? 8 : count) * num;
            count -= 8;
            num += 1;
        }

        return result;
    }
}