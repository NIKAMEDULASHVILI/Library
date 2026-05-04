create procedure usp_UpdateCountry
	@CountryID int,
	@Name nvarchar(50),
	@Description nvarchar(max) = null
as
begin
	set nocount on;

	update Countries
	set Name = @Name,
		Description = @Description,
		UpdateDate = GETDATE()
	where CountryID = @CountryID

	return 0;
end