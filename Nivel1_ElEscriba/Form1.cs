namespace Nivel1_ElEscriba;

public partial class Form1 : Form
{
    private readonly GestorArchivos gestor = new();

    public Form1()
    {
        InitializeComponent();
        lblTamanio.Text = $"Tamaño de cada registro: {Ciudadano.Tamanio} bytes  (Id:4 + Nombre:50 + Edad:4)";
    }

    // ── Guardar ──────────────────────────────────────────────────
    private void btnGuardar_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtId.Text, out int id) ||
            !int.TryParse(txtEdad.Text, out int edad) ||
            !int.TryParse(txtPosicion.Text, out int posicion) ||
            string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            MessageBox.Show("Completa todos los campos correctamente.", "Error");
            return;
        }

        var c = new Ciudadano(id, txtNombre.Text.Trim(), edad);
        long offset = (long)posicion * Ciudadano.Tamanio;

        gestor.Guardar(c, posicion);

        lstResultados.Items.Add($"[GUARDADO] Posición: {posicion} | Offset: {offset} bytes");
        lstResultados.Items.Add($"  → {c}");
        ActualizarInfo();
    }

    // ── Leer ─────────────────────────────────────────────────────
    private void btnLeer_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtPosicion.Text, out int posicion))
        {
            MessageBox.Show("Ingresa una posición válida.", "Error");
            return;
        }

        long offset = (long)posicion * Ciudadano.Tamanio;
        var resultado = gestor.Leer(posicion);

        if (resultado.HasValue)
        {
            lstResultados.Items.Add($"[LEIDO] Posición: {posicion} | Offset: {offset} bytes");
            lstResultados.Items.Add($"  → {resultado.Value}");
        }
        else
        {
            lstResultados.Items.Add($"[LEIDO] Posición {posicion} — sin datos o fuera de rango.");
        }
    }

    // ── Generar datos de prueba ──────────────────────────────────
    private void btnGenerar_Click(object sender, EventArgs e)
    {
        string[] nombres = ["Ana García", "Luis López", "María Martínez", "Carlos Rodríguez",
                            "Elena Fernández", "Pedro Sánchez", "Laura González", "Miguel Torres"];
        var rand = new Random();

        for (int i = 0; i < 20; i++)
        {
            var c = new Ciudadano(i + 1, nombres[i % nombres.Length], rand.Next(18, 70));
            gestor.Guardar(c, i);
        }

        lstResultados.Items.Add("[GENERADO] 20 registros de prueba guardados (posiciones 0-19).");
        ActualizarInfo();
    }

    // ── Limpiar lista ────────────────────────────────────────────
    private void btnLimpiar_Click(object sender, EventArgs e) => lstResultados.Items.Clear();

    // ── Actualizar etiqueta de info ──────────────────────────────
    private void ActualizarInfo()
    {
        lblInfo.Text = $"Archivo: ciudadanos.dat  |  Registros: {gestor.ContarRegistros()}  |  Tamaño: {gestor.TamanioBytes()} bytes";
    }
}