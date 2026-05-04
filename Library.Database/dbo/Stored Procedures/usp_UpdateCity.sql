create procedure usp_UpdateCity
	@CityID int,
	@Name nvarchar(50),
	@CountryID int,
	@Description nvarchar(max) = null
as
begin
	set nocount on;

	update Cities
	set Name = @Name,
		CountryID = @CountryID,
		Description = @Description,
		UpdateDate = GETDATE()
	where CityID = @CityID

	return 0;
end