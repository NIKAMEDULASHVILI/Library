create function fn_IsUnitPriceValidForBorrowing (
	@BorrowingID int,
	@UnitPrice money
)
returns bit
as
begin
	declare @IsValid bit = 0;
	declare @SubscriptionID int;

	select @SubscriptionID = SubscriptionID
	from Borrowings
	where BorrowingID = @BorrowingID

	if (
		(@SubscriptionID is null and @UnitPrice >= 0) or
		(@SubscriptionID is not null and @UnitPrice = 0)
	)
	begin
		set @IsValid = 1;
	end

	return @IsValid;
end