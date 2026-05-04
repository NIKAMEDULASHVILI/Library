create procedure usp_UpdateNationality
	@NationalityID int,
	@Name nvarchar(100)
as
begin
	set nocount on;

	update Nationalities
	set Name = @Name,
		UpdateDate = GETDATE()
	where NationalityID = @NationalityID

	return 0;
end