using System.Threading;

public class FooBar
{
    enum State { Foo, Bar }
    State state;
    private int n;
    object lockObj = new();

    public FooBar(int n)
    {
        this.n = n;
    }

    public void Foo(Action printFoo)
    {
        lock (lockObj)
        {
            for (int i = 0; i < n; i++)
            {
                while (state != State.Foo)
                    Monitor.Wait(lockObj);

                printFoo();
                state = State.Bar;
                Monitor.Pulse(lockObj);
            }
        }
    }

    public void Bar(Action printBar)
    {
        lock (lockObj)
        {
            for (int i = 0; i < n; i++)
            {
                while (state != State.Bar)
                    Monitor.Wait(lockObj);

                printBar();
                state = State.Foo;
                Monitor.Pulse(lockObj);
            }
        }
    }
}