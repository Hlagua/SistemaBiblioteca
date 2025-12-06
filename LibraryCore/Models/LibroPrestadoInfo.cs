namespace LibraryCore.Models
{
    public class LibroPrestadoInfo
    {
        public Book Libro { get; }
        public User Usuario { get; }

        public LibroPrestadoInfo(Book libro, User usuario)
        {
            Libro = libro;
            Usuario = usuario;
        }
    }
}
