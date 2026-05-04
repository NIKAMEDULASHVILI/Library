create view vw_BookDetails
as
select 
    b.BookID, b.Title, b.Annotation, b.PublisherID, b.ISBN, b.PublishedYear,
    b.Condition, b.Comment, b.IsActive, b.CreateDate, b.UpdateDate
from Books b
where b.IsActive = 1