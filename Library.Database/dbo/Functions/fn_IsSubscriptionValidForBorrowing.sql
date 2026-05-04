create function fn_IsSubscriptionValidForBorrowing (
    @SubscriptionID int,
    @CustomerID int,
    @BorrowDate date
)
returns bit
as
begin
    return (
        select case
            when exists (
                select 1
                from Subscriptions
                where SubscriptionID = @SubscriptionID
                  and CustomerID = @CustomerID
                  and IsActive = 1
                  and @BorrowDate between StartDate and EndDate
            )
            then 1 else 0
        end
    );
end