select
    t.id,
    case
        when t.p_id is null then 'Root'
        when child.id is null then 'Leaf'
        else 'Inner'
    end as [type]
from [Tree] as t
outer apply
(
    select case when exists 
    (
        select id
        from [Tree]
        where p_id = t.id
    )
    then 1 else null end as id

) child