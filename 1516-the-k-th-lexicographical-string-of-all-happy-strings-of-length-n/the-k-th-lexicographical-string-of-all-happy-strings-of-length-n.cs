public class Solution
{
    public string GetHappyString(int n, int k)
    {
        var result = new StringBuilder(n);
        Search();
        return result.ToString();

        bool Search(int i = 0)
        {
            if (i == n)
                return --k == 0;

            for (var letter = 'a'; letter <= 'c'; letter++)
            {
                if (result.Length == 0 || result[^1] != letter)
                {
                    result.Append(letter);

                    if (Search(i + 1))
                        return true;

                    result.Length -= 1;
                }
            }

            return false;
        }
    }
}