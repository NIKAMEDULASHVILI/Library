create table Publishers (
	PublisherID int primary key identity (1, 1),
	Name nvarchar(50) not null check (len(Name) > 2),
	Email nvarchar(50) not null check (Email like '%@%.%') unique,
	Phone varchar(50) not null,
	Website nvarchar(50) check (Website like '%.%.%'),
	AddressLine1 nvarchar(150) not null,
	AddressLine2 nvarchar(150),
	ZipCode varchar(20),
	CityID int not null,
	IsActive bit not null default (1),
	CreateDate datetime not null default (GETDATE()),
	UpdateDate datetime,
	foreign key (CityID) references Cities(CityID)
)