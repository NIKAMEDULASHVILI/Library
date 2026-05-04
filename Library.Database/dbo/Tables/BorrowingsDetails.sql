create table BorrowingsDetails (
	BookID int not null,
	BorrowingID int not null,
	Quantity int not null check (Quantity > 0),
	UnitPrice money not null check (UnitPrice >= 0),
	primary key (BookID, BorrowingID),
	foreign key (BookID) references Books(BookID),
	foreign key (BorrowingID) references Borrowings(BorrowingID)
)