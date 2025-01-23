with P as
(
    select count(product_key) as total from Product
),
C as
(
    select customer_id, count(distinct product_key) as bought
    from Customer
    group by customer_id
)
select C.customer_id
from C, P
where P.total = C.bought
