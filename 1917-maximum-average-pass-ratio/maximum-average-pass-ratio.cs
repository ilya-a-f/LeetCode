public class Solution
{
    record struct Class(int Pass, int Total)
    {
        public double Ratio => 1d * Pass / Total;
        public double RatioExtra => 1d * (Pass + 1) / (Total + 1);
        public double Priority => Ratio - RatioExtra;
        public void AddExtraStudent() { Pass++; Total++; }
    }

    public double MaxAverageRatio(int[][] classes, int extraStudents)
    {
        var queue = new PriorityQueue<Class, double>();
        queue.EnsureCapacity(classes.Length);

        foreach (var c in classes)
        {
            var pass  = c[0];
            var total = c[1];
            var clazz = new Class(pass, total);
            queue.Enqueue(clazz, clazz.Priority);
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