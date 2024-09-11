public class Solution
{
    public PolyNode AddPoly(PolyNode poly1, PolyNode poly2)
    {
        PolyNode result = null;
        ref var current = ref result;

        while (poly1 != null || poly2 != null)
        {
            var power = int.MinValue;
            var coeff = int.MinValue;

            if (poly1 != null && poly2 != null && poly1.power == poly2.power)
            {
                coeff = poly1.coefficient + poly2.coefficient;
                power = poly1.power;
                poly1 = poly1.next;
                poly2 = poly2.next;
            }
            else if (poly2 == null || poly1?.power > poly2?.power)
            {
                coeff = poly1.coefficient;
                power = poly1.power;
                poly1 = poly1.next;
            }
            else if (poly1 == null || poly1?.power < poly2?.power)
            {
                coeff = poly2.coefficient;
                power = poly2.power;
                poly2 = poly2.next;
            }

            if (coeff != 0)
            {
                current = new(coeff, power);
                current = ref current.next;
            }
        }

        return result;        
    }
}