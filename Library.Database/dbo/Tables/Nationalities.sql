create table Nationalities (
	NationalityID int primary key identity (1, 1),
	Name nvarchar(100) not null check (len(Name) > 1) unique,
	IsActive bit not null default 1,
	CreateDate datetime not null default getdate(),
	UpdateDate datetime null
)