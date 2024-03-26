public class Solution
{
    public string ThousandSeparator(int n) => int.DivRem(n, 1000) switch
    {
        (var d, var r) when d == 0 => $"{r}",
        (var d, var r) when r <  10 => $"{ThousandSeparator(d)}.00{r}",
        (var d, var r) when r <  100 => $"{ThousandSeparator(d)}.0{r}",
        (var d, var r) when r <  1000 => $"{ThousandSeparator(d)}.{r}",
    };
}