with cnt as
(
    select customer_id, count(distinct product_key) as products
    from Customer
    group by customer_id
)
select customer_id
from cnt
where products - (select count(*) from Product) = 0
