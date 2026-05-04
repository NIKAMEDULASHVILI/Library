create procedure usp_GetCountry
	@CountryID int
as
begin
	set nocount on;

	select *
	from vw_CountryDetails
	where CountryID = @CountryID;

	return 0;
end