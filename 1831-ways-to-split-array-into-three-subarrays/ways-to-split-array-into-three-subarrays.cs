public class Solution
{
	// @TrickyCat
	public int WaysToSplit(int[] nums)
	{
		int n = nums.Length;
		var prefix = new int[n];
		prefix[0] = nums[0];
		for (int i = 1; i < n; i++) prefix[i] = prefix[i - 1] + nums[i];

		long ans = 0;

		for (int i = 0, left = 0; i < n; i++)
		{
			left += nums[i];

			var minIdx = FstIndexOfGTE(left * 2, i + 1);
			if (minIdx == -1) { break; }

			var maxIdx = LstIndexOfLTE(left + (prefix[^1] - left) / 2, i + 1);
			if (maxIdx == n - 1) { maxIdx--; /* ensure `right` subarray is non-empty */ }
			if (minIdx > maxIdx) { continue; }
			

			ans += maxIdx - minIdx + 1;
		}

		return (int)(ans % 1_000_000_007);



		int FstIndexOfGTE(int val, int startIdx)
		{
			int lo = startIdx, hi = n - 1, ans = -1;
			while (lo <= hi)
			{
				var mid = (lo + hi) / 2;
				if (prefix[mid] < val)
				{
					lo = mid + 1;
				}
				else
				{
					ans = mid;
					hi = mid - 1;
				}
			}
			return ans;
		}

		int LstIndexOfLTE(int val, int startIdx)
		{
			int lo = startIdx, hi = n - 1, ans = -1;
			while (lo <= hi)
			{
				var mid = (lo + hi) / 2;
				if (prefix[mid] <= val)
				{
					ans = mid;
					lo = mid + 1;
				}
				else
				{
					hi = mid - 1;
				}
			}
			return ans;
		}
	}
}