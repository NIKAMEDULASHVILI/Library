create table GenreBooks(
	GenreID int not null,
	BookID int not null,
	primary key (GenreID, BookID),
	foreign key (GenreID) references Genres(GenreID),
	foreign key (BookID) references Books(BookID)
)