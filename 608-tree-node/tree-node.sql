select
    t.id,
    case
        when t.p_id is null then 'Root'
        when exists
        (
            select 1
            from [Tree]
            where p_id = t.id
        ) then 'Inner'
        else 'Leaf'
    end as [type]
from [Tree] as t