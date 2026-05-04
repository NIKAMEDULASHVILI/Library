create procedure usp_InsertSubscription
	@CustomerID int,
	@DurationType tinyint,
	@StartDate date,
	@Price money,
	@SubscriptionID int output
as
begin
	set nocount on;

	declare @EndDate date = dbo.fn_CalculateEndDate(@StartDate, @DurationType);

	if @EndDate is null
    begin
        RAISERROR('Invalid DurationType. Must be between 1 and 4.', 16, 1);
        return -1;
    end

	insert into Subscriptions (CustomerID, DurationType, StartDate, EndDate, Price)
	values (@CustomerID, @DurationType, @StartDate, @EndDate, @Price)
	
	set @SubscriptionID = SCOPE_IDENTITY();

	return 0;
end