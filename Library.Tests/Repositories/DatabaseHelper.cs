using Library.Repositories;

namespace Library.Tests.Repositories;

internal static class DatabaseHelper
{
    private static readonly string ConnectionString = ConfigurationManager.ConnectionString;

    internal static void ClearDatabase()
    {
        using SqlConnection connection = new(ConnectionString);
        connection.Open();

        using SqlCommand command = new(@"
                -- Delete children first
                delete from BorrowingsDetails;
                delete from Borrowings;
                delete from Subscriptions;

                delete from AuthorBooks;
                delete from GenreBooks;

                delete from Books;

                delete from Authors;
                delete from Customers;
                delete from Publishers;

                delete from Cities;
                delete from Countries;
                delete from Nationalities;
                delete from Genres;

                -- Reseed identities
                dbcc checkident ('Genres', reseed, 0);
                dbcc checkident ('Nationalities', reseed, 0);
                dbcc checkident ('Countries', reseed, 0);
                dbcc checkident ('Cities', reseed, 0);
                dbcc checkident ('Publishers', reseed, 0);
                dbcc checkident ('Authors', reseed, 0);
                dbcc checkident ('Customers', reseed, 0);
                dbcc checkident ('Books', reseed, 0);
                dbcc checkident ('Subscriptions', reseed, 0);
                dbcc checkident ('Borrowings', reseed, 0);
            ", connection);
        command.ExecuteNonQuery();
    }

    internal static void SeedDatabase()
    {
        using SqlConnection connection = new(ConnectionString);
        connection.Open();

        using SqlCommand command = new(@"
                insert into Countries (Name, Description) values
                ('USA', 'United States of America'),
                ('Canada', 'Country in North America'),
                ('Armenia', 'Country in the Caucasus'),
                ('Azerbaijan', 'Country in the Caucasus');
                
                insert into Nationalities (Name) values
                ('Armenian'),
                ('American'),
                ('Canadian');

                insert into Genres (Name, Description, IsForKids) values
                ('Science Fiction', 'Fiction based on imagined future scientific discoveries', 0),
                ('Fantasy', 'Fiction with magical or supernatural elements', 0),
                ('Mystery', 'Fiction dealing with the solution of a crime or unraveling secrets', 0);

                insert into Cities (Name, CountryID) values
                ('Yerevan', 3),
                ('New York', 1),
                ('Toronto', 2);

                insert into Publishers (Name, Email, Phone, AddressLine1, CityID) values
                ('Orion Books', 'contact@orionbooks.com', '+1-212-555-0198', '45 West 21st Street', 1),
                ('Emerald Press', 'info@emeraldpress.org', '+44-20-7946-0821', '12 Greenway Road', 2),
                ('Sunrise Publishing', 'hello@sunrisepub.net', '+61-3-9010-4422', '88 Harbour Drive', 3);

                insert into Authors (FirstName, LastName, Gender, NationalityID) values
                ('John', 'Doe', 'M', 2),
                ('Jane', 'Smith', 'F', 3),
                ('Emily', 'Johnson', 'F', 1),
                ('Robert', 'Brown', 'M', 2);

                insert into Customers (FirstName, LastName, Email, Phone, PIN, AddressLine1, CityID) values
                ('Anna', 'Petrosyan', 'anna.petrosyan@example.com', '+995-599-123456', '452100', '12 Rustaveli Avenue', 1),
                ('Michael', 'Smith', 'm.smith@example.org', '+1-202-555-0147', '839000', '220 Elm Street', 2),
                ('Leila', 'Khan', 'leila.khan@example.net', '+44-7700-900321', '275400', '78 Oxford Road', 3);    

                insert into Books (Title, Annotation, PublisherID, ISBN, PublishedYear, Condition) values
                ('The Great Adventure', 'An epic journey through uncharted lands.', 1, '978-3-16-148410-0', 2020, 5),
                ('Science Wonders', 'Exploring the marvels of modern science.', 3, '978-0-306-40615-7', 2021, 3),
                ('Mystery of the Old Mansion', 'A thrilling mystery novel set in a haunted mansion.', 2, '978-1-234-56789-7', 2018, 4),
                ('Fantasy Realm', 'Dive into a world of magic and mythical creatures.', 1, '978-1-86197-876-9', 2019, 5);

                insert into Subscriptions (CustomerID, DurationType, StartDate, EndDate, Price) values
                (1, 4, '2025-12-01', '2026-12-01', 9.99),
                (2, 2, '2024-01-01', '2024-04-01', 99.99),
                (3, 3, '2024-02-01', '2024-08-01', 9.99);

                insert into Borrowings (CustomerID, SubscriptionID, BorrowDate, DueDate) values
                (1, 1, '2025-12-04', '2025-12-18'),
                (2, null, '2024-03-05', '2024-03-20'),
                (3, 3, '2024-03-10', '2024-03-25'); 

                insert into GenreBooks (GenreID, BookID) values
                (1, 3),
                (2, 1),
                (3, 2);

                insert into AuthorBooks (AuthorID, BookID) values
                (1, 1),
                (2, 2),
                (3, 3);

                insert into BorrowingsDetails (BookID, BorrowingID, Quantity, UnitPrice) values
                (1, 1, 1, 0),
                (2, 2, 1, 9.99),
                (3, 3, 1, 0);
            ", connection);
        command.ExecuteNonQuery();
    }
}
