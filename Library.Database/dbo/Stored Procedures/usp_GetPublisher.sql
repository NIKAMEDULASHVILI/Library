create procedure usp_GetPublisher
	@PublisherID int
as
begin
	set nocount on;

	select *
	from vw_PublisherDetails
	where PublisherID = @PublisherID;

	return 0;
end