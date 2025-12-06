using LibraryCore.Services;
using Xunit;
using System.Linq;

namespace LibraryTests
{
    public class LibraryConsultasTests
    {
        [Fact]
        public void ObtenerLibrosDisponibles_DebeRetornarSoloLibrosConStockMayorCero()
        {
            var servicio = new LibraryService();

            // Registrar usuarios para poder prestar
            servicio.RegisterUser(1, "Daniel");

            // Registrar libros con stock > 0
            servicio.RegisterBook("L001", "Clean Code", "Martin", 3);
            servicio.RegisterBook("L002", "DDD", "Evans", 1);
            servicio.RegisterBook("L003", "Refactoring", "Fowler", 1);

            // Consumimos el único ejemplar del libro L002 → stock queda 0
            servicio.PrestarLibro("L002", 1);

            // Obtener libros disponibles
            var disponibles = servicio.ObtenerLibrosDisponibles().ToList();

            // L001 tiene stock 3 → disponible
            // L002 tenía stock 1 pero se prestó → stock ahora es 0 → NO debe aparecer
            // L003 tiene stock 1 → disponible

            Assert.Equal(2, disponibles.Count);
            Assert.Contains(disponibles, l => l.Code == "L001");
            Assert.Contains(disponibles, l => l.Code == "L003");
            Assert.DoesNotContain(disponibles, l => l.Code == "L002");
        }



        [Fact]
        public void ObtenerLibrosPrestados_DebeRetornarLibroYUsuarioDeCadaPrestamo()
        {
            var servicio = new LibraryService();

            servicio.RegisterUser(1, "Daniel");
            servicio.RegisterUser(2, "Pedro");

            servicio.RegisterBook("L001", "Clean Code", "Martin", 2);
            servicio.RegisterBook("L002", "DDD", "Evans", 1);

            servicio.PrestarLibro("L001", 1);
            servicio.PrestarLibro("L002", 2);

            var lista = servicio.ObtenerLibrosPrestados().ToList();

            Assert.Equal(2, lista.Count);

            Assert.Contains(lista, x => x.Libro.Code == "L001" && x.Usuario.Id == 1);
            Assert.Contains(lista, x => x.Libro.Code == "L002" && x.Usuario.Id == 2);
        }

        [Fact]
        public void ObtenerHistorialPorUsuario_DebeRetornarTodosLosPrestamosDelUsuario()
        {
            var servicio = new LibraryService();

            servicio.RegisterUser(1, "Daniel");
            servicio.RegisterUser(2, "Pedro");

            servicio.RegisterBook("L001", "Clean Code", "Martin", 2);
            servicio.RegisterBook("L002", "DDD", "Evans", 1);

            servicio.PrestarLibro("L001", 1);
            servicio.PrestarLibro("L002", 1);
            servicio.PrestarLibro("L001", 2);

            var historial = servicio.ObtenerHistorialPorUsuario(1).ToList();

            Assert.Equal(2, historial.Count);
            Assert.All(historial, h => Assert.Equal(1, h.CodigoUsuario));
        }




    }
}
