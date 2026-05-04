create procedure usp_InsertBook
	@Title nvarchar(225),
	@Annotation nvarchar(max),
	@PublisherID int = null,
	@ISBN varchar(13),
	@PublishedYear int,
	@Condition tinyint,
	@Comment nvarchar(500) = null,
	@BookID int output
as
begin 
	set nocount on;

	insert into Books(Title, Annotation, PublisherID, ISBN, PublishedYear, Condition, Comment)
	values (@Title, @Annotation, @PublisherID, @ISBN, @PublishedYear, @Condition, @Comment);

	set @BookID = SCOPE_IDENTITY();

	return 0;
end
go

create procedure usp_UpdateBook
	@BookID int,
	@Title nvarchar(225),
	@Annotation nvarchar(max),
	@PublisherID int = null,
	@ISBN varchar(13),
	@PublishedYear int,
	@Condition tinyint,
	@Comment nvarchar(500) = null
as
begin
	set nocount on;

	update Books
	set	Title = @Title,
		Annotation = @Annotation,
		PublisherID = @PublisherID,
		ISBN = @ISBN,
		PublishedYear = @PublishedYear,
		Condition = @Condition,
		Comment = @Comment,
		UpdateDate = GETDATE()
	where BookID = @BookID;

	return 0;
end
go

create procedure usp_DeleteBook
	@BookID int
as
begin
	set nocount on;

	update Books
	set IsActive = 0,
		UpdateDate = GETDATE()
	where BookID = @BookID;

	return 0;
end
go

create view vw_BookDetails
as
select 
    b.BookID, b.Title,
    STRING_AGG(a.FirstName + ' ' + a.LastName, ', ') as Authors,
    b.Annotation, p.Name as Publisher,
    STRING_AGG(g.Name, ', ') as Genres,
    b.ISBN, b.PublishedYear, b.Condition, b.Comment
from Books b
    inner join Publishers p on b.PublisherID = p.PublisherID
    inner join AuthorBooks ab on b.BookID = ab.BookID
    inner join Authors a on a.AuthorID = ab.AuthorID
    inner join GenreBook gb on gb.BookID = b.BookID
    inner join Genres g on g.GenreID = gb.GenreID
where b.IsActive = 1
group by b.BookID, b.Title, b.Annotation, p.Name, 
		 b.ISBN, b.PublishedYear, b.Condition, b.Comment;
go

create procedure usp_GetBook
	@BookID int
as
begin
	set nocount on;

	select *
	from vw_BookDetails
	where BookID = @BookID;
	
	return 0;
end
go

create procedure usp_SearchBooks
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_BookDetails
	where Title like '%' + @SearchTerm + '%'
	   or Authors like '%' + @SearchTerm + '%'
	   or Genres like '%' + @SearchTerm + '%'
       or Publisher like '%' + @SearchTerm + '%'
       or ISBN like '%' + @SearchTerm + '%'
       or Annotation like '%' + @SearchTerm + '%'
	order by Title;
end
go

create procedure usp_InsertCountry
	@Name nvarchar(50),
	@Description nvarchar(max) = null,
	@CountryID int output
as
begin
	set nocount on;

	insert into Countries (Name, Description)
	values (@Name, @Description)

	set @CountryID = SCOPE_IDENTITY();

	return 0;
end
go

create procedure usp_UpdateCountry
	@CountryID int,
	@Name nvarchar(50),
	@Description nvarchar(max) = null
as
begin
	set nocount on;

	update Countries
	set Name = @Name,
		Description = @Description,
		UpdateDate = GETDATE()
	where CountryID = @CountryID

	return 0;
end
go

create procedure usp_DeleteCountry
	@CountryID int
as
begin
	set nocount on;

	update Countries
	set IsActive = 0,
		UpdateDate = GETDATE()
	where CountryID = @CountryID

	return 0;
end
go

create view vw_CountryDetails
as
select c.CountryID, c.Name, c.Description
from Countries c
where IsActive = 1
go

create procedure usp_GetCountry
	@CountryID int
as
begin
	set nocount on;

	select *
	from vw_CountryDetails
	where CountryID = @CountryID;

	return 0;
end
go

create procedure usp_SearchCountry
	@SearchTerm nvarchar(100) 
as
begin
	set nocount on;

	select *
	from vw_CountryDetails
	where Name like '%' + @SearchTerm + '%'
	   or Description like '%' + @SearchTerm + '%'
	order by Name;

	return 0;
end
go

create procedure usp_InsertCity
	@Name nvarchar(50),
	@CountryID int,
	@Description nvarchar(max) = null,
	@CityID int output
as
begin
	set nocount on;

	insert into Cities (Name, CountryID, Description)
	values (@Name, @CountryID, @Description)

	set @CityID = SCOPE_IDENTITY();

	return 0;
end
go

create procedure usp_UpdateCity
	@CityID int,
	@Name nvarchar(50),
	@CountryID int,
	@Description nvarchar(max) = null
as
begin
	set nocount on;

	update Cities
	set Name = @Name,
		CountryID = @CountryID,
		Description = @Description,
		UpdateDate = GETDATE()
	where CityID = @CityID

	return 0;
end
go

create procedure usp_DeleteCity
	@CityID int
as
begin
	set nocount on;

	update Cities
	set IsActive = 0,
		UpdateDate = GETDATE()
	where CityID = @CityID

	return 0;
end
go

create view vw_CityDetails
as
select ci.CityID, ci.Name, ci.CountryID, c.Name as CountryName, ci.Description
from Cities ci
inner join Countries c on ci.CountryID = c.CountryID
where ci.IsActive = 1 and c.IsActive = 1
go

create procedure usp_GetCity
	@CityID int
as
begin
	set nocount on;

	select *
	from vw_CityDetails
	where CityID = @CityID;

	return 0;
end
go

create procedure usp_SearchCity
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_CityDetails
	where Name like '%' + @SearchTerm + '%'
	   or Description like '%' + @SearchTerm + '%'
	order by Name;

	return 0;
end
go

create procedure usp_InsertNationality
	@Name nvarchar(100),
	@NationalityID int output
as
begin
	set nocount on;

	insert into Nationalities (Name)
	values (@Name)
	set @NationalityID = SCOPE_IDENTITY();

	return 0;
end
go

create procedure usp_UpdateNationality
	@NationalityID int,
	@Name nvarchar(100)
as
begin
	set nocount on;

	update Nationalities
	set Name = @Name,
		UpdateDate = GETDATE()
	where NationalityID = @NationalityID

	return 0;
end
go

create procedure usp_DeleteNationality
	@NationalityID int
as
begin
	set nocount on;

	update Nationalities
	set IsActive = 0,
		UpdateDate = GETDATE()
	where NationalityID = @NationalityID

	return 0;
end
go

create view vw_NationalityDetails
as
select NationalityID, Name
from Nationalities
where IsActive = 1
go

create procedure usp_GetNationality
	@NationalityID int
as
begin
	set nocount on;

	select *
	from vw_NationalityDetails
	where NationalityID = @NationalityID;

	return 0;
end
go

create procedure usp_SearchNationality
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_NationalityDetails
	where Name like '%' + @SearchTerm + '%'
	order by Name;

	return 0;
end
go

create procedure usp_InsertAuthor
	@FirstName nvarchar(20),
	@LastName nvarchar(50) = null,
	@Gender char(1),
	@BirthDate date = null,
	@NationalityID int = null,
	@CityID int = null,
	@Biography nvarchar(max) = null,
	@Comment nvarchar(max) = null,
	@AuthorID int output
as
begin
	set nocount on;

	insert into Authors (FirstName, LastName, Gender, BirthDate, NationalityID, CityID, Biography, Comment)
	values (@FirstName, @LastName, @Gender, @BirthDate, @NationalityID, @CityID, @Biography, @Comment)

	set @AuthorID = SCOPE_IDENTITY();
	
	return 0;
end
go

create procedure usp_UpdateAuthor
	@AuthorID int,
	@FirstName nvarchar(20),
	@LastName nvarchar(50) = null,
	@Gender char(1),
	@BirthDate date = null,
	@NationalityID int = null,
	@CityID int = null,
	@Biography nvarchar(max) = null,
	@Comment nvarchar(max) = null
as
begin
	set nocount on;

	update Authors
	set FirstName = @FirstName,
		LastName = @LastName,
		Gender = @Gender,
		BirthDate = @BirthDate,
		NationalityID = @NationalityID,
		CityID = @CityID,
		Biography = @Biography,
		Comment = @Comment,
		UpdateDate = GETDATE()
	where AuthorID = @AuthorID

	return 0;
end
go	

create procedure usp_DeleteAuthor
	@AuthorID int
as
begin
	set nocount on;

	update Authors
	set IsActive = 0,
		UpdateDate = GETDATE()
	where AuthorID = @AuthorID

	return 0;
end
go

create view vw_AuthorDetails
as
select a.AuthorID, CONCAT(a.FirstName, ' ', a.LastName) as Name, a.Gender,
	   a.BirthDate, n.Name as Nationality, c.Name as City, co.Name as Country, 
	   a.Biography, a.Comment
from Authors a
inner join Nationalities n on a.NationalityID = n.NationalityID
inner join Cities c on a.CityID = c.CityID
inner join Countries co on c.CountryID = co.CountryID
where a.IsActive = 1 and n.IsActive = 1 and c.IsActive = 1 and co.IsActive = 1
go

create procedure usp_GetAuthor
	@AuthorID int
as
begin
	set nocount on;

	select *
	from vw_AuthorDetails
	where AuthorID = @AuthorID;

	return 0;
end
go

create procedure usp_SearchAuthor
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_AuthorDetails
	where Name like '%' + @SearchTerm + '%'
	   or Gender like '%' + @SearchTerm + '%'
	   or Biography like '%' + @SearchTerm + '%'
	   or Comment like '%' + @SearchTerm + '%'
	   or Nationality like '%' + @SearchTerm + '%'
	   or City like '%' + @SearchTerm + '%'
	   or Country like '%' + @SearchTerm + '%'
	   or BirthDate like '%' + @SearchTerm + '%'
	order by Name;

	return 0;
end
go

create procedure usp_InsertGenre
	@Name nvarchar(50),
	@ParentID int = null,
	@Description nvarchar(500),
	@IsForKids bit,
	@GenreID int output
as
begin
	set nocount on;

	insert into Genres (Name, ParentID, Description, IsForKids)
	values (@Name, @ParentID, @Description, @IsForKids)

	set @GenreID = SCOPE_IDENTITY();

	return 0;
end
go

create procedure usp_UpdateGenre
	@GenreID int,
	@Name nvarchar(50),
	@ParentID int = null,
	@Description nvarchar(500),
	@IsForKids bit
as
begin
	set nocount on;

	update Genres
	set Name = @Name,
		ParentID = @ParentID,
		Description = @Description,
		IsForKids = @IsForKids,
		UpdateDate = GETDATE()
	where GenreID = @GenreID

	return 0;
end
go

create procedure usp_DeleteGenre
	@GenreID int
as
begin
	set nocount on;

	update Genres
	set IsActive = 0,
		UpdateDate = GETDATE()
	where GenreID = @GenreID

	return 0;
end
go

create view vw_GenreDetails
as
select g.GenreID, g.Name, 
	   p.Name as ParentGenre,
	   g.Description, g.IsForKids
from Genres g
left join Genres p on g.ParentID = p.GenreID
where g.IsActive = 1 and (p.IsActive = 1 or p.GenreID is null)
go

create procedure usp_GetGenre
	@GenreID int
as
begin
	set nocount on;

	select *
	from vw_GenreDetails
	where GenreID = @GenreID;

	return 0;
end
go

create procedure usp_SearchGenre
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_GenreDetails
	where Name like '%' + @SearchTerm + '%'
	   or ParentGenre like '%' + @SearchTerm + '%'
	   or Description like '%' + @SearchTerm + '%'
	order by Name;
	return 0;
end
go

create procedure usp_InsertPublisher
	@Name nvarchar(50),
	@Email nvarchar(50),
	@Phone varchar(50),
	@Website nvarchar(50) = null,
	@AddressLine1 nvarchar(150),
	@AddressLine2 nvarchar(150) = null,
	@ZipCode varchar(20) = null,
	@CityID int,
	@PublisherID int output
as
begin
	set nocount on;

	insert into Publishers (Name, Email, Phone, Website, AddressLine1, AddressLine2, ZipCode, CityID)
	values (@Name, @Email, @Phone, @Website, @AddressLine1, @AddressLine2, @ZipCode, @CityID)

	set @PublisherID = SCOPE_IDENTITY();

	return 0;
end
go


