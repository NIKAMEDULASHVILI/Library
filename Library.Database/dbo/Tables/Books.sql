create table Books (
	BookID int primary key identity (1, 1),
	Title nvarchar(225) not null check (len(Title) > 1),
	Annotation nvarchar(max) not null,
	PublisherID int,
	ISBN varchar(20) not null unique check (len(replace(ISBN, '-', '')) in (10, 13)),
	PublishedYear int not null check (PublishedYear <= YEAR(GETDATE())),
	Condition tinyint not null check (Condition between 1 and 5),
	Comment nvarchar(500),
	IsActive bit not null default (1),
	CreateDate datetime not null default (GETDATE()),
	UpdateDate datetime,
	foreign key (PublisherID) references Publishers(PublisherID)
)