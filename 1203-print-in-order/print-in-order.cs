using System.Threading;

public class Foo
{
    object lockObj = new();
    ManualResetEventSlim t;
    bool firstPrinted = false;
    bool secndPrinted = false;
    bool thirdPrinted = false;

    public Foo() { }

    public void First(Action printFirst)
    {
        lock (lockObj)
        {
            printFirst();
            firstPrinted = true;
            Monitor.PulseAll(lockObj);
        }
    }

    public void Second(Action printSecond)
    {
        lock (lockObj)
        {
            while (!firstPrinted)
                Monitor.Wait(lockObj);

            printSecond();
            secndPrinted = true;
            Monitor.PulseAll(lockObj);
        }
    }

    public void Third(Action printThird)
    {
        lock (lockObj)
        {
            while (!secndPrinted)
                Monitor.Wait(lockObj);

            printThird();
            thirdPrinted = true;
            Monitor.PulseAll(lockObj);
        }
    }
}