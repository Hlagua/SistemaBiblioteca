namespace LibraryCore.Models
{
    public class Prestamo
    {
        public string CodigoLibro { get; }
        public int CodigoUsuario { get; }
        public DateTime FechaPrestamo { get; }
        public DateTime? FechaDevolucion { get; private set; }

        public Prestamo(string codigoLibro, int codigoUsuario)
        {
            CodigoLibro = codigoLibro;
            CodigoUsuario = codigoUsuario;
            FechaPrestamo = DateTime.Now;
        }

        public void MarcarDevuelto()
        {
            FechaDevolucion = DateTime.Now;
        }
    }
}
