create table Countries (
	CountryID int primary key identity (1, 1),
	Name nvarchar(50) not null check (len(Name) > 1) unique,
	Description nvarchar(max),
	IsActive bit not null default (1),
	CreateDate datetime not null default (GETDATE()),
	UpdateDate datetime
)