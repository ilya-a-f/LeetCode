public class Solution
{
    public long DividePlayers(int[] skill)
    {
        var result = 0L;
        Array.Sort(skill);
        var target = skill[0] + skill[^1];

        for (int i = 0, j = skill.Length - 1; i < j; i++, j--)
        {
            if (skill[i] + skill[j] == target)
                result += skill[i] * skill[j];
            else
                return -1;
        }

        return result;        
    }
}