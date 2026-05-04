create table AuthorBooks (
	AuthorID int not null,
	BookID int not null,
	primary key (AuthorID, BookID),
	foreign key (AuthorID) references Authors(AuthorID),
	foreign key (BookID) references Books(BookID)
)