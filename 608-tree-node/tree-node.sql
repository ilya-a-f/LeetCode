select
    t.id,
    case
        when t.p_id is null then 'Root'
        when c.p_id is null then 'Leaf'
        else 'Inner'
    end as [type]
from [Tree] as t
outer apply
(
    select top 1 1 as p_id
    from [Tree]
    where p_id = t.id
) c