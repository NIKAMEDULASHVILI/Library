create table Borrowings (
	BorrowingID int primary key identity (1, 1),
	CustomerID int not null,
	SubscriptionID int,
	BorrowDate date not null default GETDATE(),
	DueDate date not null,
	ReturnDate date,
	IsCancelled bit not null default(0),
	CreateDate datetime not null default GETDATE(),
	UpdateDate datetime,
	foreign key (CustomerID) references Customers(CustomerID),
	foreign key (SubscriptionID) references Subscriptions(SubscriptionID),
	check (BorrowDate < DueDate),
	check (ReturnDate is null or ReturnDate >= BorrowDate)
)