create view vw_AuthorDetails
as
select a.AuthorID, a.FirstName, a.LastName, a.Gender, a.BirthDate, a.NationalityID, 
	   a.CityID, a.Biography, a.Comment, a.IsActive, a.CreateDate, a.UpdateDate
from Authors a
where a.IsActive = 1