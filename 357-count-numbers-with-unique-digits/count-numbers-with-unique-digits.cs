public class Solution
{
    public int CountNumbersWithUniqueDigits(int n)
    {
        var result = 0;
        var used = new bool[10];
        Search(index: 0);
        return result;

        void Search(int index)
        {
            result += 1;

            if (index == n)
                return;

            var start = index == 0 ? 1 : 0;

            for (var i = start; i <= 9; i++)
            {
                if (!used[i])
                {
                    used[i] = true;
                    Search(index + 1);
                    used[i] = false;
                }
            }
        }
    }
}