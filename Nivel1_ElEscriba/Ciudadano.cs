using System.Runtime.InteropServices;

namespace Nivel1_ElEscriba;

// Estructura de tamaño fijo:
//   Id     = 4 bytes
//   Nombre = 50 bytes
//   Edad   = 4 bytes
//   TOTAL  = 58 bytes
//
// Pack = 1 evita que el compilador agregue bytes de relleno (padding).
// Esto garantiza que cada registro siempre ocupe exactamente 58 bytes en disco.

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
public struct Ciudadano
{
    public int Id;

    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)]
    public string Nombre;

    public int Edad;

    public Ciudadano(int id, string nombre, int edad)
    {
        Id = id;
        Nombre = nombre;
        Edad = edad;
    }

    // Tamaño del registro en bytes (siempre 58)
    public static int Tamanio => Marshal.SizeOf<Ciudadano>();

    public override string ToString() => $"ID: {Id} | Nombre: {Nombre} | Edad: {Edad}";
}