create procedure usp_InsertPublisher
	@Name nvarchar(50),
	@Email nvarchar(50),
	@Phone varchar(50),
	@Website nvarchar(50) = null,
	@AddressLine1 nvarchar(150),
	@AddressLine2 nvarchar(150) = null,
	@ZipCode varchar(20) = null,
	@CityID int,
	@PublisherID int output
as
begin
	set nocount on;

	insert into Publishers (Name, Email, Phone, Website, AddressLine1, AddressLine2, ZipCode, CityID)
	values (@Name, @Email, @Phone, @Website, @AddressLine1, @AddressLine2, @ZipCode, @CityID)

	set @PublisherID = SCOPE_IDENTITY();

	return 0;
end