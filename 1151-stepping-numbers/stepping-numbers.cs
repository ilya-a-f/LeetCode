public class Solution
{
    public IList<int> CountSteppingNumbers(int low, int high)
    {
        var result = new HashSet<int>();

        for (var i = 0; i <= 9; i++)
            Generate(num: i);

        return result.Order().ToList();

        void Generate(long num)
        {
            if (low <= num && num <= high)
                result.Add((int)num);

            if (num >= high)
                return;
            
            if (num % 10 != 9)
                Generate(num * 10 + num % 10 + 1);
            
            if (num % 10 != 0)
                Generate(num * 10 + num % 10 - 1);
        }
    }
}