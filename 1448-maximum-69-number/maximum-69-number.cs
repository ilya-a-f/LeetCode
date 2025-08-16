public class Solution
{
    public int Maximum69Number (int num)
    {
        var str = num.ToString().ToCharArray().AsSpan();
		foreach (ref var ch in str)
		{
            if (ch == '6')
            {
    		    ch = '9';
                break;
            }
		}
		
		return int.Parse(str);
    }
}