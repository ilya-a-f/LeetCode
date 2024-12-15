public class Solution
{
    record struct Class(int Pass, int Total)
    {
        public double Ratio => 1d * Pass / Total;
        public double Priority => 1d * Pass / Total - 1d * (Pass + 1) / (Total + 1);
        public void AddExtraStudent() { Pass++; Total++; }
    }

    public double MaxAverageRatio(int[][] classes, int extraStudents)
    {
        var queue = new PriorityQueue<Class, double>(classes.Length);

        foreach (var c in classes)
        {
            if (c is [var pass, var total])
            {
                var clazz = new Class(pass, total);
                queue.Enqueue(clazz, clazz.Priority);
            }
        }

        while (extraStudents --> 0)
        {
            var clazz = queue.Dequeue();
            clazz.AddExtraStudent();
            queue.Enqueue(clazz, clazz.Priority);
        }

        return queue.UnorderedItems.Average(item => item.Element.Ratio);
    }
}