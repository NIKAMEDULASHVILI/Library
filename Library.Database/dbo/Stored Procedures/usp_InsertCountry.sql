create procedure usp_InsertCountry
	@Name nvarchar(50),
	@Description nvarchar(max) = null,
	@CountryID int output
as
begin
	set nocount on;

	insert into Countries (Name, Description)
	values (@Name, @Description)

	set @CountryID = SCOPE_IDENTITY();

	return 0;
end