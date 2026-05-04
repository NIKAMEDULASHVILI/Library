create procedure usp_GetCity
	@CityID int
as
begin
	set nocount on;

	select *
	from vw_CityDetails
	where CityID = @CityID;

	return 0;
end