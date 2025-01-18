select
    t.id,
    case
        when t.p_id is null then 'Root'
        when c.id is null then 'Leaf'
        else 'Inner'
    end as [type]
from [Tree] as t
outer apply
(
    select top 1 id
    from [Tree]
    where p_id = t.id
) c