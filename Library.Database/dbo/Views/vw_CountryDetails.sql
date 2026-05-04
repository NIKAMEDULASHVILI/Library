create view vw_CountryDetails
as
select c.CountryID, c.Name, c.Description, c.IsActive, c.CreateDate, c.UpdateDate
from Countries c
where IsActive = 1