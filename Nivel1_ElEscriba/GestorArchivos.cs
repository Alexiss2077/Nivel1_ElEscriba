using System.Text;

namespace Nivel1_ElEscriba;

public class GestorArchivos
{
    private readonly string archivo = "ciudadanos.dat";

    // Guarda un ciudadano en la posición indicada
    public void Guardar(Ciudadano c, int posicion)
    {
        using var fs = new FileStream(archivo, FileMode.OpenOrCreate, FileAccess.Write);

        // NIVEL 1 — Cálculo del Offset
        // En vez de recorrer el archivo, saltamos directo a la posición
        long offset = (long)posicion * Ciudadano.Tamanio;
        fs.Seek(offset, SeekOrigin.Begin);

        using var bw = new BinaryWriter(fs, Encoding.UTF8, leaveOpen: true);
        bw.Write(c.Id);
        bw.Write(c.Nombre.PadRight(50).ToCharArray()); // siempre 50 caracteres
        bw.Write(c.Edad);
    }

    // Lee un ciudadano de la posición indicada
    public Ciudadano? Leer(int posicion)
    {
        if (!File.Exists(archivo))
            return null;

        using var fs = new FileStream(archivo, FileMode.Open, FileAccess.Read);

        long offset = (long)posicion * Ciudadano.Tamanio;
        if (offset >= fs.Length)
            return null;

        fs.Seek(offset, SeekOrigin.Begin);

        using var br = new BinaryReader(fs, Encoding.UTF8, leaveOpen: true);
        int id = br.ReadInt32();
        string nombre = new string(br.ReadChars(50)).TrimEnd();
        int edad = br.ReadInt32();

        return new Ciudadano(id, nombre, edad);
    }

    // Cuántos registros hay en el archivo
    public int ContarRegistros()
    {
        if (!File.Exists(archivo)) return 0;
        return (int)(new FileInfo(archivo).Length / Ciudadano.Tamanio);
    }

    public bool Existe() => File.Exists(archivo);
    public long TamanioBytes() => Existe() ? new FileInfo(archivo).Length : 0;
}