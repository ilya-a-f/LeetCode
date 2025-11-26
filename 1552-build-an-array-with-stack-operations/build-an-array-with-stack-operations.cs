public class Solution
{
    public IList<string> BuildArray(int[] target, int n)
    {
        var index = 0;
        var result = new List<string>();

        for (var i = 1; i <= n && index < target.Length; i++)
        {
            result.Add("Push");

            if (target[index] != i)
                result.Add("Pop");
            else
                index += 1;
        }

        return result;
    }
}