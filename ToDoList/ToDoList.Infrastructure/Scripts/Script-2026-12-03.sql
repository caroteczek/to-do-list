alter table tasks
alter column Priority varchar(20) null
  
update tasks set Priority = 
    CASE priority
        WHEN '1' THEN 'Low'
        WHEN '2' THEN 'Medium'
        WHEN '3' THEN 'High'
        ELSE priority
    END