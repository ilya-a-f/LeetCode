select
    t.id,
    case
        when t.p_id is null then 'Root'
        when child.p_id is null then 'Leaf'
        else 'Inner'
    end as [type]
from [Tree] as t
outer apply
(
    select top 1 c.p_id
    from [Tree] as c
    where c.p_id = t.id
) child