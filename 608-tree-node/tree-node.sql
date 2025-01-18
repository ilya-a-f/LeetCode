select
    t.id,
    case
        when t.p_id is null then 'Root'
        when p.p_id is null then 'Leaf'
        else 'Inner'
    end as [type]
from [Tree] as t
    left join
    (
        select distinct p_id from [Tree]
    ) p on t.id = p.p_id