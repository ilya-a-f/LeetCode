public class Solution
{
    public int ShoppingOffers(
        IList<int> price, IList<IList<int>> specials, IList<int> needs)
    {
        var n = price.Count;
        var cache = new Dictionary<string, int>();
        return GetMinPayment();

        int GetMinPayment()
        {
            var key = string.Concat(needs);

            if (cache.TryGetValue(key, out var result))
                return result;

            var minPayment = GetFullPayment();

            foreach (var special in specials)
            {
                if (IsValid(special))
                {
                    ApplySpecial(special);
                    var payment = GetMinPayment() + special[n];
                    minPayment = Math.Min(payment, minPayment);
                    CancelSpecial(special);
                }
            }

            return cache[key] = minPayment;
        }

        int GetFullPayment()
        {
            var payment = 0;

            for (var i = 0; i < n; i++)
                payment += needs[i] * price[i];

            return payment;
        }

        bool IsValid(IList<int> special)
        {
            for (var j = 0; j < n; j++)
            {
                if (needs[j] < special[j])
                    return false;
            }

            return true;
        }

        void ApplySpecial(IList<int> special)
        {
            for (var j = 0; j < n; j++)
                needs[j] -= special[j];
        }

        void CancelSpecial(IList<int> special)
        {
            for (var j = 0; j < n; j++)
                needs[j] += special[j];
        }
    }
}