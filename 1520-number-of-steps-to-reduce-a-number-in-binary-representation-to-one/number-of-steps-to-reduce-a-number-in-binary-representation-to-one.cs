public class Solution
{
    public int NumSteps(string s) =>
        s.Skip(1).Reverse().Aggregate(
            seed: (steps: 0, carry: 0),
            func: (a, c) => (a.carry + c) switch
            {
                '0' => (a.steps + 1, 0),
                '1' => (a.steps + 2, 1),
                '2' => (a.steps + 1, 1),
            },
            resultSelector: a => a.steps + a.carry);
}