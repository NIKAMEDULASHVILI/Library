create table Customers (
	CustomerID int primary key identity (1, 1),
	FirstName nvarchar(50) not null,
	LastName nvarchar(50) not null,
	Email varchar(50) not null check (Email LIKE '%@%.%') unique,
	Phone varchar(50) not null,
	PIN varchar(15) not null check (len(PIN) >= 6) unique,
	AddressLine1 nvarchar(150) not null,
	AddressLine2 nvarchar(150),
	ZipCode varchar(20),
	CityID int,
	RegistrationDate date not null default GETDATE() check (RegistrationDate <= GETDATE()),
	IsActive bit not null default (1),
	CreateDate datetime not null default (GETDATE()),
	UpdateDate datetime,
	foreign key (CityID) references Cities(CityID)
)