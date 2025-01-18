select
    t.id,
    case
        when t.p_id is null then 'Root'
        when exists
        (
            select c.id
            from [Tree] as c
            where c.p_id = t.id
        ) then 'Inner'
        else 'Leaf'
    end as [type]
from [Tree] as t