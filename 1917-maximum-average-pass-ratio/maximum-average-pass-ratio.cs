public class Solution
{
    record struct Class(double Pass, double Total)
    {
        public double Ratio => (double)Pass / Total;
        public double ExtraRatio => (double)(Pass + 1) / (Total + 1);
        public double Priority => Ratio - ExtraRatio;
        public void AddExtraStudent() { Pass++; Total++; }
    }

    public double MaxAverageRatio(int[][] classes, int extraStudents)
    {
        var queue = new PriorityQueue<Class, double>();
        queue.EnsureCapacity(classes.Length);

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