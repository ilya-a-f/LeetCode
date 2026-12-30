using System.Threading;

enum State { Foo, Bar }

public class FooBar
{
    int n = 0;
    object lockObj = new();
    State state = State.Foo;

    public FooBar(int n)
    {
        this.n = n;
    }

    public void Foo(Action printFoo)
    {
        lock (lockObj)
        {
            for (var i = 0; i < n; i++)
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
            for (var i = 0; i < n; i++)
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