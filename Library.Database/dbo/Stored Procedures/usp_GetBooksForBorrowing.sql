create procedure usp_GetBooksForBorrowing
    @BorrowingID int
as
begin
    set nocount on;

    select b.BookID, b.Title, b.Annotation, b.PublisherID, b.ISBN, b.PublishedYear, 
           b.Condition, b.Comment, b.IsActive, b.CreateDate, b.UpdateDate
    from BorrowingsDetails bd
        inner join Books b on bd.BookID = b.BookID
    where bd.BorrowingID = @BorrowingID and b.IsActive = 1;

    return 0;
end