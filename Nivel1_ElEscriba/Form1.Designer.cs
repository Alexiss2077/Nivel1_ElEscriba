namespace Nivel1_ElEscriba;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitulo = new Label();
        lblTamanio = new Label();
        grpDatos = new GroupBox();
        lblId = new Label();
        txtId = new TextBox();
        lblNombre = new Label();
        txtNombre = new TextBox();
        lblEdad = new Label();
        txtEdad = new TextBox();
        lblPosicion = new Label();
        txtPosicion = new TextBox();
        lblFormula = new Label();
        btnGuardar = new Button();
        btnLeer = new Button();
        btnGenerar = new Button();
        btnLimpiar = new Button();
        lstResultados = new ListBox();
        lblResultados = new Label();
        lblInfo = new Label();
        grpDatos.SuspendLayout();
        SuspendLayout();
        // 
        // lblTitulo
        // 
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitulo.Location = new Point(12, 12);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(430, 30);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "📜 Nivel 1 — El Escriba (Acceso Directo)";
        // 
        // lblTamanio
        // 
        lblTamanio.AutoSize = true;
        lblTamanio.ForeColor = Color.DarkBlue;
        lblTamanio.Location = new Point(12, 45);
        lblTamanio.Name = "lblTamanio";
        lblTamanio.Size = new Size(153, 20);
        lblTamanio.TabIndex = 1;
        lblTamanio.Text = "Tamaño de registro: ...";
        // 
        // grpDatos
        // 
        grpDatos.Controls.Add(lblId);
        grpDatos.Controls.Add(txtId);
        grpDatos.Controls.Add(lblNombre);
        grpDatos.Controls.Add(txtNombre);
        grpDatos.Controls.Add(lblEdad);
        grpDatos.Controls.Add(txtEdad);
        grpDatos.Controls.Add(lblPosicion);
        grpDatos.Controls.Add(txtPosicion);
        grpDatos.Controls.Add(lblFormula);
        grpDatos.Location = new Point(12, 68);
        grpDatos.Name = "grpDatos";
        grpDatos.Size = new Size(560, 130);
        grpDatos.TabIndex = 2;
        grpDatos.TabStop = false;
        grpDatos.Text = "Datos del Ciudadano";
        // 
        // lblId
        // 
        lblId.AutoSize = true;
        lblId.Location = new Point(10, 30);
        lblId.Name = "lblId";
        lblId.Size = new Size(27, 20);
        lblId.TabIndex = 0;
        lblId.Text = "ID:";
        // 
        // txtId
        // 
        txtId.Location = new Point(50, 27);
        txtId.Name = "txtId";
        txtId.Size = new Size(60, 27);
        txtId.TabIndex = 1;
        txtId.Text = "1";
        // 
        // lblNombre
        // 
        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(130, 30);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(67, 20);
        lblNombre.TabIndex = 2;
        lblNombre.Text = "Nombre:";
        // 
        // txtNombre
        // 
        txtNombre.Location = new Point(190, 27);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(180, 27);
        txtNombre.TabIndex = 3;
        txtNombre.Text = "Juan Pérez";
        // 
        // lblEdad
        // 
        lblEdad.AutoSize = true;
        lblEdad.Location = new Point(385, 30);
        lblEdad.Name = "lblEdad";
        lblEdad.Size = new Size(46, 20);
        lblEdad.TabIndex = 4;
        lblEdad.Text = "Edad:";
        // 
        // txtEdad
        // 
        txtEdad.Location = new Point(430, 27);
        txtEdad.Name = "txtEdad";
        txtEdad.Size = new Size(50, 27);
        txtEdad.TabIndex = 5;
        txtEdad.Text = "25";
        // 
        // lblPosicion
        // 
        lblPosicion.AutoSize = true;
        lblPosicion.Location = new Point(10, 70);
        lblPosicion.Name = "lblPosicion";
        lblPosicion.Size = new Size(88, 20);
        lblPosicion.TabIndex = 6;
        lblPosicion.Text = "Posición (n):";
        // 
        // txtPosicion
        // 
        txtPosicion.Location = new Point(100, 67);
        txtPosicion.Name = "txtPosicion";
        txtPosicion.Size = new Size(60, 27);
        txtPosicion.TabIndex = 7;
        txtPosicion.Text = "0";
        // 
        // lblFormula
        // 
        lblFormula.AutoSize = true;
        lblFormula.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFormula.ForeColor = Color.DarkGreen;
        lblFormula.Location = new Point(10, 110);
        lblFormula.Name = "lblFormula";
        lblFormula.Size = new Size(527, 20);
        lblFormula.TabIndex = 8;
        lblFormula.Text = "→  Offset = n × 58 bytes   (FileStream.Seek directo, sin recorrer el archivo)";
        // 
        // btnGuardar
        // 
        btnGuardar.Location = new Point(12, 210);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(110, 35);
        btnGuardar.TabIndex = 3;
        btnGuardar.Text = "💾 Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += btnGuardar_Click;
        // 
        // btnLeer
        // 
        btnLeer.Location = new Point(135, 210);
        btnLeer.Name = "btnLeer";
        btnLeer.Size = new Size(110, 35);
        btnLeer.TabIndex = 4;
        btnLeer.Text = "📂 Leer";
        btnLeer.UseVisualStyleBackColor = true;
        btnLeer.Click += btnLeer_Click;
        // 
        // btnGenerar
        // 
        btnGenerar.Location = new Point(258, 210);
        btnGenerar.Name = "btnGenerar";
        btnGenerar.Size = new Size(160, 35);
        btnGenerar.TabIndex = 5;
        btnGenerar.Text = "🎲 Generar 20 Registros";
        btnGenerar.UseVisualStyleBackColor = true;
        btnGenerar.Click += btnGenerar_Click;
        // 
        // btnLimpiar
        // 
        btnLimpiar.Location = new Point(432, 210);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(100, 35);
        btnLimpiar.TabIndex = 6;
        btnLimpiar.Text = "🗑 Limpiar";
        btnLimpiar.UseVisualStyleBackColor = true;
        btnLimpiar.Click += btnLimpiar_Click;
        // 
        // lstResultados
        // 
        lstResultados.Font = new Font("Consolas", 9.5F);
        lstResultados.FormattingEnabled = true;
        lstResultados.Location = new Point(12, 275);
        lstResultados.Name = "lstResultados";
        lstResultados.Size = new Size(760, 270);
        lstResultados.TabIndex = 8;
        // 
        // lblResultados
        // 
        lblResultados.AutoSize = true;
        lblResultados.Location = new Point(12, 258);
        lblResultados.Name = "lblResultados";
        lblResultados.Size = new Size(84, 20);
        lblResultados.TabIndex = 7;
        lblResultados.Text = "Resultados:";
        // 
        // lblInfo
        // 
        lblInfo.AutoSize = true;
        lblInfo.ForeColor = Color.Gray;
        lblInfo.Location = new Point(12, 558);
        lblInfo.Name = "lblInfo";
        lblInfo.Size = new Size(167, 20);
        lblInfo.TabIndex = 9;
        lblInfo.Text = "Archivo: ciudadanos.dat";
        // 
        // Form1
        // 
        ClientSize = new Size(790, 585);
        Controls.Add(lblTitulo);
        Controls.Add(lblTamanio);
        Controls.Add(grpDatos);
        Controls.Add(btnGuardar);
        Controls.Add(btnLeer);
        Controls.Add(btnGenerar);
        Controls.Add(btnLimpiar);
        Controls.Add(lblResultados);
        Controls.Add(lstResultados);
        Controls.Add(lblInfo);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Nivel 1 — El Escriba | Archivos de Acceso Directo";
        grpDatos.ResumeLayout(false);
        grpDatos.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    // Controles
    private System.Windows.Forms.Label lblTitulo;
    private System.Windows.Forms.Label lblTamanio;
    private System.Windows.Forms.GroupBox grpDatos;
    private System.Windows.Forms.Label lblId;
    private System.Windows.Forms.TextBox txtId;
    private System.Windows.Forms.Label lblNombre;
    private System.Windows.Forms.TextBox txtNombre;
    private System.Windows.Forms.Label lblEdad;
    private System.Windows.Forms.TextBox txtEdad;
    private System.Windows.Forms.Label lblPosicion;
    private System.Windows.Forms.TextBox txtPosicion;
    private System.Windows.Forms.Label lblFormula;
    private System.Windows.Forms.Button btnGuardar;
    private System.Windows.Forms.Button btnLeer;
    private System.Windows.Forms.Button btnGenerar;
    private System.Windows.Forms.Button btnLimpiar;
    private System.Windows.Forms.ListBox lstResultados;
    private System.Windows.Forms.Label lblResultados;
    private System.Windows.Forms.Label lblInfo;
}