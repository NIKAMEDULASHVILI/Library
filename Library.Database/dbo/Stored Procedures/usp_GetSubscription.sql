create procedure usp_GetSubscription
	@SubscriptionID int
as
begin
	set nocount on;

	select *
	from vw_SubscriptionDetails
	where SubscriptionID = @SubscriptionID;

	return 0;
end