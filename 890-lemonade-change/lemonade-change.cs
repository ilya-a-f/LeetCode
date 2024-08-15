public class Solution
{
    public bool LemonadeChange(int[] bills, int five = 0, int ten = 0) =>
        bills.All(bill => (bill, ten) switch
        {
            ( 5, _) => (five += 1) >= 0,
            (10, _) => (five -= 1) >= 0 & ++ten >= 0,
            (20, 0) => (five -= 3) >= 0,
            (20, _) => (five -= 1) >= 0 & --ten >= 0,
        });
}