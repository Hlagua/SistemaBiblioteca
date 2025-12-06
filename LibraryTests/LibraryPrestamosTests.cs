using LibraryCore.Services;
using Xunit;

namespace LibraryTests
{
    public class LibraryPrestamosTests
    {
        [Fact]
        public void PrestarLibro_DebeFallar_SiLibroNoExiste()
        {
            var servicio = new LibraryService();

            Assert.Throws<KeyNotFoundException>(() =>
                servicio.PrestarLibro("L001", 1));
        }


        [Fact]
        public void PrestarLibro_DebeFallar_SiUsuarioNoExiste()
        {
            var servicio = new LibraryService();

            // Registramos un libro válido
            servicio.RegisterBook("L001", "Clean Code", "Martin", 2);

            Assert.Throws<KeyNotFoundException>(() =>
                servicio.PrestarLibro("L001", 99));
        }


        [Fact]
        public void PrestarLibro_DebeFallar_CuandoElStockSeAgota()
        {
            var servicio = new LibraryService();

            servicio.RegisterUser(1, "Daniel");
            servicio.RegisterBook("L001", "Clean Code", "Martin", 1); // stock inicial = 1

            // Primer préstamo: se consume el único ejemplar
            servicio.PrestarLibro("L001", 1);

            // Segundo préstamo: stock ahora es 0 → debe lanzar excepción
            Assert.Throws<InvalidOperationException>(() =>
                servicio.PrestarLibro("L001", 1));
        }



        [Fact]
        public void PrestarLibro_DebeDisminuirStockYRegistrarPrestamo()
        {
            var servicio = new LibraryService();

            servicio.RegisterUser(1, "Daniel");
            servicio.RegisterBook("L001", "Clean Code", "Martin", 2);

            servicio.PrestarLibro("L001", 1);

            var libro = servicio.GetBook("L001");
            Assert.Equal(1, libro.Stock);

            var prestamos = servicio.ObtenerPrestamos().ToList();
            Assert.Single(prestamos);
            Assert.Equal("L001", prestamos[0].CodigoLibro);
            Assert.Equal(1, prestamos[0].CodigoUsuario);
        }



    }



}
