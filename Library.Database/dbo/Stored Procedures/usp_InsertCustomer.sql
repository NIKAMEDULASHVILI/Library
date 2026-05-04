create procedure usp_InsertCustomer
	@FirstName nvarchar(50),
	@LastName nvarchar(50),
	@Email varchar(50),
	@Phone varchar(50),
	@PIN varchar(15),
	@AddressLine1 nvarchar(150),
	@AddressLine2 nvarchar(150) = null,
	@ZipCode varchar(20) = null,
	@CityID int = null,
	@RegistrationDate date = null,
	@CustomerID int output
as
begin
	set nocount on;

	insert into Customers (FirstName, LastName, Email, Phone, PIN, AddressLine1, AddressLine2, ZipCode, CityID, RegistrationDate)
	values (@FirstName, @LastName, @Email, @Phone, @PIN, @AddressLine1, @AddressLine2, @ZipCode, @CityID, ISNULL(@RegistrationDate, GETDATE()))
	
	set @CustomerID = SCOPE_IDENTITY();
	
	return 0;
end