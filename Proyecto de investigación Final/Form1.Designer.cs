namespace Proyecto_de_investigación_Final
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox tbRegistros;
        private System.Windows.Forms.Button btnGenerarNumeros;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.ListBox lstDatos;
        private System.Windows.Forms.ListBox lstOrdenado;
        private System.Windows.Forms.Button btnOrdenar;
        private System.Windows.Forms.Button btnSelectionSort;
        private System.Windows.Forms.Button btnMergeSort;
        private System.Windows.Forms.TextBox tbBuscar;
        private System.Windows.Forms.Button btnJumpSearch;
        private System.Windows.Forms.Button btnInterpolationSearch;
        private System.Windows.Forms.Label lblInicio;
        private System.Windows.Forms.Label lblFin;
        private System.Windows.Forms.Label lblDuracion;
        private System.Windows.Forms.Label lblResultado;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tbRegistros = new System.Windows.Forms.TextBox();
            this.btnGenerarNumeros = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lstDatos = new System.Windows.Forms.ListBox();
            this.lstOrdenado = new System.Windows.Forms.ListBox();
            this.btnOrdenar = new System.Windows.Forms.Button();
            this.btnSelectionSort = new System.Windows.Forms.Button();
            this.btnMergeSort = new System.Windows.Forms.Button();
            this.tbBuscar = new System.Windows.Forms.TextBox();
            this.btnJumpSearch = new System.Windows.Forms.Button();
            this.btnInterpolationSearch = new System.Windows.Forms.Button();
            this.lblInicio = new System.Windows.Forms.Label();
            this.lblFin = new System.Windows.Forms.Label();
            this.lblDuracion = new System.Windows.Forms.Label();
            this.lblResultado = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // tbRegistros
            // 
            this.tbRegistros.Location = new System.Drawing.Point(20, 20);
            this.tbRegistros.Name = "tbRegistros";
            this.tbRegistros.Size = new System.Drawing.Size(150, 22);
            this.tbRegistros.TabIndex = 0;
            // 
            // btnGenerarNumeros
            // 
            this.btnGenerarNumeros.Location = new System.Drawing.Point(180, 20);
            this.btnGenerarNumeros.Name = "btnGenerarNumeros";
            this.btnGenerarNumeros.Size = new System.Drawing.Size(130, 30);
            this.btnGenerarNumeros.TabIndex = 1;
            this.btnGenerarNumeros.Text = "Generar Números";
            this.btnGenerarNumeros.UseVisualStyleBackColor = true;
            this.btnGenerarNumeros.Click += new System.EventHandler(this.btnGenerarNumeros_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(320, 20);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(520, 25);
            this.progressBar1.TabIndex = 2;
            // 
            // lstDatos
            // 
            this.lstDatos.ItemHeight = 16;
            this.lstDatos.Location = new System.Drawing.Point(20, 100);
            this.lstDatos.Name = "lstDatos";
            this.lstDatos.Size = new System.Drawing.Size(250, 388);
            this.lstDatos.TabIndex = 3;
            // 
            // lstOrdenado
            // 
            this.lstOrdenado.ItemHeight = 16;
            this.lstOrdenado.Location = new System.Drawing.Point(280, 100);
            this.lstOrdenado.Name = "lstOrdenado";
            this.lstOrdenado.Size = new System.Drawing.Size(250, 388);
            this.lstOrdenado.TabIndex = 4;
            // 
            // btnOrdenar
            // 
            this.btnOrdenar.Location = new System.Drawing.Point(540, 100);
            this.btnOrdenar.Name = "btnOrdenar";
            this.btnOrdenar.Size = new System.Drawing.Size(120, 30);
            this.btnOrdenar.TabIndex = 5;
            this.btnOrdenar.Text = "Ordenar (Selection)";
            this.btnOrdenar.UseVisualStyleBackColor = true;
            this.btnOrdenar.Click += new System.EventHandler(this.btnOrdenar_Click);
            // 
            // btnSelectionSort
            // 
            this.btnSelectionSort.Location = new System.Drawing.Point(540, 140);
            this.btnSelectionSort.Name = "btnSelectionSort";
            this.btnSelectionSort.Size = new System.Drawing.Size(120, 30);
            this.btnSelectionSort.TabIndex = 6;
            this.btnSelectionSort.Text = "Selection Sort";
            this.btnSelectionSort.UseVisualStyleBackColor = true;
            this.btnSelectionSort.Click += new System.EventHandler(this.btnSelectionSort_Click);
            // 
            // btnMergeSort
            // 
            this.btnMergeSort.Location = new System.Drawing.Point(540, 180);
            this.btnMergeSort.Name = "btnMergeSort";
            this.btnMergeSort.Size = new System.Drawing.Size(120, 30);
            this.btnMergeSort.TabIndex = 7;
            this.btnMergeSort.Text = "Merge Sort";
            this.btnMergeSort.UseVisualStyleBackColor = true;
            this.btnMergeSort.Click += new System.EventHandler(this.btnMergeSort_Click);
            // 
            // tbBuscar
            // 
            this.tbBuscar.Location = new System.Drawing.Point(540, 230);
            this.tbBuscar.Name = "tbBuscar";
            this.tbBuscar.Size = new System.Drawing.Size(120, 22);
            this.tbBuscar.TabIndex = 8;
            // 
            // btnJumpSearch
            // 
            this.btnJumpSearch.Location = new System.Drawing.Point(540, 260);
            this.btnJumpSearch.Name = "btnJumpSearch";
            this.btnJumpSearch.Size = new System.Drawing.Size(120, 30);
            this.btnJumpSearch.TabIndex = 9;
            this.btnJumpSearch.Text = "Jump Search";
            this.btnJumpSearch.UseVisualStyleBackColor = true;
            this.btnJumpSearch.Click += new System.EventHandler(this.btnJumpSearch_Click);
            // 
            // btnInterpolationSearch
            // 
            this.btnInterpolationSearch.Location = new System.Drawing.Point(540, 300);
            this.btnInterpolationSearch.Name = "btnInterpolationSearch";
            this.btnInterpolationSearch.Size = new System.Drawing.Size(120, 30);
            this.btnInterpolationSearch.TabIndex = 10;
            this.btnInterpolationSearch.Text = "Interpolation Search";
            this.btnInterpolationSearch.UseVisualStyleBackColor = true;
            this.btnInterpolationSearch.Click += new System.EventHandler(this.btnInterpolationSearch_Click);
            // 
            // lblInicio
            // 
            this.lblInicio.Location = new System.Drawing.Point(20, 60);
            this.lblInicio.Name = "lblInicio";
            this.lblInicio.Size = new System.Drawing.Size(200, 25);
            this.lblInicio.TabIndex = 11;
            this.lblInicio.Text = "Tiempo Inicio:";
            // 
            // lblFin
            // 
            this.lblFin.Location = new System.Drawing.Point(230, 60);
            this.lblFin.Name = "lblFin";
            this.lblFin.Size = new System.Drawing.Size(200, 25);
            this.lblFin.TabIndex = 12;
            this.lblFin.Text = "Tiempo Fin:";
            // 
            // lblDuracion
            // 
            this.lblDuracion.Location = new System.Drawing.Point(440, 60);
            this.lblDuracion.Name = "lblDuracion";
            this.lblDuracion.Size = new System.Drawing.Size(200, 25);
            this.lblDuracion.TabIndex = 13;
            this.lblDuracion.Text = "Duración:";
            // 
            // lblResultado
            // 
            this.lblResultado.Location = new System.Drawing.Point(540, 340);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(300, 25);
            this.lblResultado.TabIndex = 14;
            this.lblResultado.Text = "Resultado:";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.tbRegistros);
            this.Controls.Add(this.btnGenerarNumeros);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.lstDatos);
            this.Controls.Add(this.lstOrdenado);
            this.Controls.Add(this.btnOrdenar);
            this.Controls.Add(this.btnSelectionSort);
            this.Controls.Add(this.btnMergeSort);
            this.Controls.Add(this.tbBuscar);
            this.Controls.Add(this.btnJumpSearch);
            this.Controls.Add(this.btnInterpolationSearch);
            this.Controls.Add(this.lblInicio);
            this.Controls.Add(this.lblFin);
            this.Controls.Add(this.lblDuracion);
            this.Controls.Add(this.lblResultado);
            this.Name = "Form1";
            this.Text = "Análisis de Algoritmos";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}

