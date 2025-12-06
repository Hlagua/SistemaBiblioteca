using LibraryCore.Services;
using Xunit;

namespace LibraryTests
{
    public class LibraryDevolucionesTests
    {
        [Fact]
        public void DevolverLibro_DebeFallar_SiPrestamoNoExiste()
        {
            var servicio = new LibraryService();

            servicio.RegisterUser(1, "Daniel");
            servicio.RegisterBook("L001", "Clean Code", "Martin", 3);

            Assert.Throws<InvalidOperationException>(() =>
                servicio.DevolverLibro("L001", 1));
        }


        [Fact]
        public void DevolverLibro_DebeMarcarPrestamoComoDevuelto()
        {
            var servicio = new LibraryService();

            servicio.RegisterUser(1, "Daniel");
            servicio.RegisterBook("L001", "Clean Code", "Martin", 1);

            servicio.PrestarLibro("L001", 1);

            servicio.DevolverLibro("L001", 1);

            var prestamo = servicio.ObtenerPrestamos().First();

            Assert.NotNull(prestamo.FechaDevolucion);
        }

        [Fact]
        public void DevolverLibro_DebeAumentarStock()
        {
            var servicio = new LibraryService();

            servicio.RegisterUser(1, "Daniel");
            servicio.RegisterBook("L001", "Clean Code", "Martin", 1);

            servicio.PrestarLibro("L001", 1);
            servicio.DevolverLibro("L001", 1);

            var libro = servicio.GetBook("L001");
            Assert.Equal(1, libro.Stock);
        }


    }
}
