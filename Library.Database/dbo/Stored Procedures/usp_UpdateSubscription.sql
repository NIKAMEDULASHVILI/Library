create procedure usp_UpdateSubscription
	@SubscriptionID int,
	@CustomerID int,
	@DurationType tinyint,
	@StartDate date,
	@Price money
as
begin
	set nocount on;

	declare @EndDate date = dbo.fn_CalculateEndDate(@StartDate, @DurationType);

	if @EndDate is null
    begin
        RAISERROR('Invalid DurationType. Must be between 1 and 4.', 16, 1);
        return -1;
    end

	update Subscriptions
	set CustomerID = @CustomerID,
		DurationType = @DurationType,
		StartDate = @StartDate,
		EndDate = @EndDate,
		Price = @Price,
		UpdateDate = GETDATE()
	where SubscriptionID = @SubscriptionID

	return 0;
end