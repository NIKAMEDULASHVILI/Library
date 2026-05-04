create view vw_NationalityDetails
as
select NationalityID, Name, IsActive, CreateDate, UpdateDate
from Nationalities
where IsActive = 1