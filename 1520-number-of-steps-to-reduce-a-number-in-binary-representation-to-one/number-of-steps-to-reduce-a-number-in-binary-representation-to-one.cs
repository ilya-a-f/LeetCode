public class Solution
{
    public int NumSteps(string s) =>
        s.Reverse().SkipLast(1).Aggregate(
            seed: (steps: 0, carry: 0),
            func: (a, c) => (c + a.carry) switch
            {
                '0' => (a.steps + 1, 0),
                '1' => (a.steps + 2, 1),
                '2' => (a.steps + 1, 1),
            },
            resultSelector: a => a.steps + a.carry);
}