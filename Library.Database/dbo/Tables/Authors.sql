create table Authors (
	AuthorID int primary key identity (1, 1),
	FirstName nvarchar(20) not null,
	LastName nvarchar(50),
	Gender char(1) not null check(Gender in ('M', 'F')),
	BirthDate date check (BirthDate <= GETDATE()),
	NationalityID int,
	CityID int,
	Biography nvarchar(max),
	Comment nvarchar(max),
	IsActive bit not null default (1),
	CreateDate datetime not null default (GETDATE()),
	UpdateDate datetime,
	foreign key (NationalityID) references Nationalities(NationalityID),
	foreign key (CityID) references Cities(CityID)
)