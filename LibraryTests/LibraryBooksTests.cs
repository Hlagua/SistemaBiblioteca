using LibraryCore.Services;
using Xunit;

namespace LibraryTests
{
    public class LibraryBooksTests
    {
        [Fact]
        public void RegisterBook_ShouldThrow_WhenStockIsZeroOrLess()
        {
            var service = new LibraryService();

            Assert.Throws<ArgumentException>(() =>
                service.RegisterBook("B001", "Clean Code", "Martin", 0));

            Assert.Throws<ArgumentException>(() =>
                service.RegisterBook("B002", "DDD", "Evans", -5));
        }

        [Fact]
        public void RegisterBook_ShouldStoreBook_WhenDataIsValid()
        {
            var service = new LibraryService();

            service.RegisterBook("B001", "Clean Code", "Martin", 3);

            var book = service.GetBook("B001");

            Assert.Equal("Clean Code", book.Title);
            Assert.Equal(3, book.Stock);
        }

        [Fact]
        public void RegisterBook_ShouldThrow_WhenCodeAlreadyExists()
        {
            var service = new LibraryService();

            service.RegisterBook("B001", "Clean Code", "Martin", 3);

            Assert.Throws<InvalidOperationException>(() =>
                service.RegisterBook("B001", "Otro", "Autor", 5));
        }
    }
}
