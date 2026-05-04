create procedure usp_DeleteSubscription
	@SubscriptionID int
as
begin
	set nocount on;

	update Subscriptions
	set IsActive = 0,
		UpdateDate = GETDATE()
	where SubscriptionID = @SubscriptionID and IsActive = 1;

	return 0;
end