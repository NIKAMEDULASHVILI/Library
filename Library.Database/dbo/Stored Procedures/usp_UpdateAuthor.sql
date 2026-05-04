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

	declare @NewHash varbinary(64);
    declare @OldHash varbinary(64);
    declare @ConcatString nvarchar(max);

    select @ConcatString =
        ISNULL(FirstName, '') + '|' + ISNULL(LastName, '') + '|' + ISNULL(Gender, '') + '|' +
        ISNULL(CONVERT(varchar, BirthDate, 23), '') + '|' +
        ISNULL(CAST(NationalityID as varchar), '') + '|' +
        ISNULL(CAST(CityID as varchar), '') + '|' +
        ISNULL(Biography, '') + '|' + ISNULL(Comment, '')
    from Authors
    where AuthorID = @AuthorID;

    set @OldHash = HASHBYTES('SHA2_256', @ConcatString);
    set @NewHash = HASHBYTES('SHA2_256',
        CONCAT_WS('|', @FirstName, @LastName, @Gender, @BirthDate, @NationalityID, @CityID, @Biography, @Comment)
    );

    if @NewHash <> @OldHash
    begin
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
        where AuthorID = @AuthorID;
    end

	return 0;
end