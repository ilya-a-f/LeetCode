public class Solution
{
    public int NumberOfPoints(IList<IList<int>> nums)
    {
        var list = nums.OrderBy(num => num[0]).ToList();
        //Console.WriteLine(string.Join(",", list.Select(it => $"[{it[0]},{it[1]}]")));
        
        var result = 0;
        var point = int.MinValue;

        for (var i = 0; i < list.Count; i++)
        {
            var it = list[i];
            //Console.WriteLine($"[{it[0]},{it[1]}] result={result}");
            var start = list[i][0];
            var end = list[i][1];

            if (start > point)
            {
                point = start;
                result += 1;
            }
            
            //Console.WriteLine($"start point = {point}");

            if (end >= point)
                result += end - point;

            point = Math.Max(point, end);

            //Console.WriteLine($"end point = {point} result={result}");
        }

        return result;
    }
}