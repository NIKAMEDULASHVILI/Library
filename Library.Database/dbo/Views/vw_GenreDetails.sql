create view vw_GenreDetails
as
select g.GenreID, g.Name, g.ParentID, g.Description, 
	   g.IsForKids, g.IsActive, g.CreateDate, g.UpdateDate
from Genres g
where g.IsActive = 1