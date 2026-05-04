create procedure usp_DeletePublisher
	@PublisherID int
as
begin
	set nocount on;

	update Publishers
	set IsActive = 0,
		UpdateDate = GETDATE()
	where PublisherID = @PublisherID and IsActive = 1;

	return 0;
end