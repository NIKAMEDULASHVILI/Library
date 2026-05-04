create procedure usp_DeleteNationality
	@NationalityID int
as
begin
	set nocount on;

	update Nationalities
	set IsActive = 0,
		UpdateDate = GETDATE()
	where NationalityID = @NationalityID and IsActive = 1;

	return 0;
end