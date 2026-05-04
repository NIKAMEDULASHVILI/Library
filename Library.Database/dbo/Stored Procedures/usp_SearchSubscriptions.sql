create procedure usp_SearchSubscriptions
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_SubscriptionDetails
	where DurationType like '%' + @SearchTerm + '%'
	   or StartDate like '%' + @SearchTerm + '%'
	   or EndDate like '%' + @SearchTerm + '%'
	   or Price like '%' + @SearchTerm + '%'

	return 0;
end