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
        var queue = new PriorityQueue<Class, double>();

        foreach (var cls in classes)
        {
            var elem = new Class(cls[0], cls[1]);
            queue.Enqueue(elem, elem.Priority);
        }

        while (extraStudents --> 0)
        {
            var cls = queue.Dequeue();
            cls.AddExtraStudent();
            queue.Enqueue(cls, cls.Priority);
        }

        return queue.UnorderedItems.Average(item => item.Element.Ratio);
    }
}