public class MovingAverage
{
    int size;
    double sum;
    Queue<int> window;

    public MovingAverage(int size)
    {
        this.size = size;
        this.window = new(size);
    }

    public double Next(int val)
    {
        if (window.Count == size)
            sum -= window.Dequeue();

        sum += val;
        window.Enqueue(val);
        return sum / window.Count;
    }
}