public class Solution
{
    public int[] ConstructDistancedSequence(int n)
    {
        var len = 2 * n - 1;
        var taken = new bool[n];
        var result = new int[len];
        var current = new int[len];
        Console.WriteLine(len);
        Search(0);
        return result;

        void Search(int index)
        {
            if (index >= len)
            {
                var all = taken.All(t => t);
                var cmp = current.Zip(result)
                    .SkipWhile(p => p.First == p.Second)
                    .Select(p => p.First - p.Second)
                    .FirstOrDefault(0);
            

                if (all && cmp > 0)
                    result = [..current];

                return;
            }
           
            if (current[index] != 0)
            {
                Search(index + 1);
                return;
            }

            for (var i = n; i >= 1; i--)
            {
                if (taken[i - 1])
                    continue;
                
                if (result[index] > i)
                    continue;
                
                var delta = i == 1 ? 0 : i;
                if (index + delta >= len || current[index + delta] != 0)
                    continue;

                taken[i - 1] = true;
                current[index] = i;
                current[index + delta] = i;

                Search(index + 1);

                taken[i - 1] = false;
                current[index] = 0;
                current[index + delta] = 0;
            }
        }
    }
}