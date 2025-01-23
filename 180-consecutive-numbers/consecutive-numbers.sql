select distinct num as ConsecutiveNums
from Logs l1
where
    exists
    (
        select 1 from Logs l2
        where l1.num = l2.num and l1.id + 1 = l2.id
    )
    and exists
    (
        select 1 from Logs l3
        where l1.num = l3.num and l1.id + 2 = l3.id
    )


