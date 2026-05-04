create procedure usp_GetNationality
	@NationalityID int
as
begin
	set nocount on;

	select *
	from vw_NationalityDetails
	where NationalityID = @NationalityID;

	return 0;
end