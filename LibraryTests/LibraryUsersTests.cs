using LibraryCore.Services;
using Xunit;

namespace LibraryTests
{
    public class LibraryUsersTests
    {
        [Fact]
        public void RegisterUser_ShouldThrow_WhenNameIsEmpty()
        {
            var service = new LibraryService();

            Assert.Throws<ArgumentException>(() =>
                service.RegisterUser(1, ""));
        }


        [Fact]
        public void RegisterUser_ShouldStoreUser_WhenDataIsValid()
        {
            var service = new LibraryService();

            service.RegisterUser(1, "Daniel");

            var user = service.GetUser(1);

            Assert.Equal("Daniel", user.Name);
            Assert.Equal(1, user.Id);
        }

        [Fact]
        public void RegisterUser_ShouldThrow_WhenIdAlreadyExists()
        {
            var service = new LibraryService();

            service.RegisterUser(1, "Daniel");

            Assert.Throws<InvalidOperationException>(() =>
                service.RegisterUser(1, "OtroNombre"));
        }



    }
}
