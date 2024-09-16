public class MovingAverage
{
    int size = 0;
    double sum = 0;
    Queue<int> values = new();

    public MovingAverage(int size)
    {
        this.size = size;
        values.EnsureCapacity(size);
    }
    
    public double Next(int val)
    {
        sum += val;
        values.Enqueue(val);
        
        if (values.Count > size)
            sum -= values.Dequeue();
        
        return sum / values.Count;        
    }
}