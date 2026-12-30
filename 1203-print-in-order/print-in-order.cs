using System.Threading;

public class Foo
{
    ManualResetEventSlim firstPrinted = new();
    ManualResetEventSlim secondPrinted = new();
    ManualResetEventSlim thirdPrinted = new();

    public Foo() { }

    public void First(Action printFirst)
    {
        printFirst();
        firstPrinted.Set();
    }

    public void Second(Action printSecond)
    {
        firstPrinted.Wait();
        printSecond();
        secondPrinted.Set();
    }

    public void Third(Action printThird)
    {
        secondPrinted.Wait();
        printThird();
        thirdPrinted.Set();
    }
}