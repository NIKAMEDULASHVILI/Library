create procedure usp_InsertCity
	@Name nvarchar(50),
	@CountryID int,
	@Description nvarchar(max) = null,
	@CityID int output
as
begin
	set nocount on;

	insert into Cities (Name, CountryID, Description)
	values (@Name, @CountryID, @Description)

	set @CityID = SCOPE_IDENTITY();

	return 0;
end