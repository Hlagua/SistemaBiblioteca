using LibraryCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LibraryCore.Services
{
    public class LibraryService
    {
        private readonly Dictionary<string, Book> _books = new();
        private readonly Dictionary<int, User> _users = new();
        private readonly List<Prestamo> _prestamos = new();
        private readonly List<User> _usuarios = new List<User>();




        public void RegisterBook(string code, string title, string author, int stock)
        {
            ValidateBook(code, stock);
            _books.Add(code, new Book(code, title, author, stock));
        }

        private void ValidateBook(string code, int stock)
        {
           if (stock <= 0)
            throw new ArgumentException("el Stock no puede ser 0");

            if (_books.ContainsKey(code))
                throw new InvalidOperationException("el codigo ya existe");
        }

        public Book GetBook(string code)
        {
            return _books[code];
        }

        public IEnumerable<Book> ObtenerTodosLosLibros()
        {
            return _books.Values;
        }



        // ==========================
        // Usuarios
        // ==========================
        public void RegisterUser(int id, string name)
        {
            ValidateUser(id, name);
            _users.Add(id, new User(id, name));
        }

        private void ValidateUser(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("el nombre es necesario");

            if (_users.ContainsKey(id))
                throw new InvalidOperationException("el id del usuario ya existe");
        }

        public User GetUser(int id)
        {
            return _users[id];
        }

        public IEnumerable<User> GetUsers()
        {
            return _users.Values;
        }




        // =============================
        // PRÉSTAMOS
        // =============================
        public void PrestarLibro(string codigoLibro, int codigoUsuario)
        {
            ValidarExistenciaLibro(codigoLibro);
            ValidarExistenciaUsuario(codigoUsuario);

            var libro = _books[codigoLibro];

            if (libro.Stock <= 0)
                throw new InvalidOperationException("No hay stock disponible.");

            libro.DecreaseStock();
            _prestamos.Add(new Prestamo(codigoLibro, codigoUsuario));
        }

        public IEnumerable<Prestamo> ObtenerPrestamos()
        {
            return _prestamos;
        }

        // VALIDACIONES
        private void ValidarExistenciaLibro(string codigoLibro)
        {
            if (!_books.ContainsKey(codigoLibro))
                throw new KeyNotFoundException("El libro no existe.");
        }

        private void ValidarExistenciaUsuario(int codigoUsuario)
        {
            if (!_users.ContainsKey(codigoUsuario))
                throw new KeyNotFoundException("El usuario no existe.");
        }


        //-------------------------

        public void DevolverLibro(string codigoLibro, int codigoUsuario)
        {
            var prestamo = _prestamos
                .FirstOrDefault(p =>
                    p.CodigoLibro == codigoLibro &&
                    p.CodigoUsuario == codigoUsuario &&
                    p.FechaDevolucion == null);

            if (prestamo == null)
                throw new InvalidOperationException("El préstamo no existe.");

            prestamo.MarcarDevuelto();
            _books[codigoLibro].IncreaseStock();
        }

        // =========================
        // CONSULTAS
        // =========================

        public IEnumerable<Book> ObtenerLibrosDisponibles()
        {
            return _books.Values.Where(l => l.Stock > 0);
        }

        public IEnumerable<LibroPrestadoInfo> ObtenerLibrosPrestados()
        {
            return _prestamos
                .Where(p => p.FechaDevolucion == null)
                .Select(p => new LibroPrestadoInfo(
                    _books[p.CodigoLibro],
                    _users[p.CodigoUsuario]
                ));
        }

        public IEnumerable<Prestamo> ObtenerHistorialPorUsuario(int codigoUsuario)
        {
            // Validación: no existe ningún usuario registrado aún
            if (_users.Count == 0)
                throw new InvalidOperationException("No hay usuarios registrados en el sistema.");

            // Validación: el usuario solicitado no existe
            if (!_users.ContainsKey(codigoUsuario))
                throw new InvalidOperationException("El usuario no existe.");

            return _prestamos.Where(p => p.CodigoUsuario == codigoUsuario);
        }





    }
}