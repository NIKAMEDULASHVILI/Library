create view vw_CityDetails
as
select ci.CityID, ci.Name, ci.CountryID, ci.Description, ci.IsActive, ci.CreateDate, ci.UpdateDate
from Cities ci
where ci.IsActive = 1