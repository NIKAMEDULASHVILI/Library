create procedure usp_DeleteCountry
	@CountryID int
as
begin
	set nocount on;

	update Countries
	set IsActive = 0,
		UpdateDate = GETDATE()
	where CountryID = @CountryID and IsActive = 1;

	return 0;
end