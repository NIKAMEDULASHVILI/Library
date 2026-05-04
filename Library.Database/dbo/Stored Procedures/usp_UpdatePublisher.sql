create procedure usp_UpdatePublisher
	@PublisherID int,
	@Name nvarchar(50),
	@Email nvarchar(50),
	@Phone varchar(50),
	@Website nvarchar(50) = null,
	@AddressLine1 nvarchar(150),
	@AddressLine2 nvarchar(150) = null,
	@ZipCode varchar(20) = null,
	@CityID int
as
begin
	set nocount on;

	update Publishers
	set Name = @Name,
		Email = @Email,
		Phone = @Phone,
		Website = @Website,
		AddressLine1 = @AddressLine1,
		AddressLine2 = @AddressLine2,
		ZipCode = @ZipCode,
		CityID = @CityID,
		UpdateDate = GETDATE()
	where PublisherID = @PublisherID

	return 0;
end