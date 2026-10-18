public class Solution {
    public int MagicalString(int n) {
        if (n < 3)
            return 1;
        byte[] numbers = new byte[n];
        numbers[0] = 1;
        numbers[1] = 2;
        numbers[2] = 2;
        int slow = 2;
        int fast = 3;
        int count = 1;
        byte currentDigit = 2;
        while (fast < n) {
            currentDigit = (byte)(3 - currentDigit);
            numbers[fast++] = currentDigit;
            if (currentDigit == 1)
                count++;
            if (fast == n)
                break;
            if (numbers[slow++] == 1)
                continue;
            numbers[fast++] = currentDigit;
            if (currentDigit == 1)
                count++;
        }
        return count;
    }
}