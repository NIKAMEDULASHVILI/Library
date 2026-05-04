create procedure usp_GetBook
	@BookID int
as
begin
	set nocount on;

	select *
	from vw_BookDetails
	where BookID = @BookID;
	
	return 0;
end