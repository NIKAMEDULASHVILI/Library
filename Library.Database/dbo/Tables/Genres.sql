create table Genres (
	GenreID int primary key identity (1, 1),
	Name nvarchar(50) not null check(len(Name) > 2) unique,
	ParentID int,
	Description nvarchar(500) not null,
	IsForKids bit not null default (0),
	IsActive bit not null default (1),
	CreateDate datetime not null default (GETDATE()),
	UpdateDate datetime,
	foreign key (ParentID) references Genres(GenreID)
)