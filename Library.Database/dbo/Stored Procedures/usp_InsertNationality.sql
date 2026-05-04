create procedure usp_InsertNationality
	@Name nvarchar(100),
	@NationalityID int output
as
begin
	set nocount on;

	insert into Nationalities (Name)
	values (@Name)
	set @NationalityID = SCOPE_IDENTITY();

	return 0;
end