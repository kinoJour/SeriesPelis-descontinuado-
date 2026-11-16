
namespace Diseño
{
    partial class FormInicio
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormInicio));
            this.label1 = new System.Windows.Forms.Label();
            this.checkedListBoxFiltros = new System.Windows.Forms.CheckedListBox();
            this.P_Superior = new System.Windows.Forms.Panel();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.P_Lateral = new System.Windows.Forms.Panel();
            this.groupMenu = new System.Windows.Forms.GroupBox();
            this.btnSeries = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnTodo = new System.Windows.Forms.Button();
            this.btnConfiguracion = new System.Windows.Forms.Button();
            this.btnPeliculas = new System.Windows.Forms.Button();
            this.btnFiltro = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.P_Principal = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.P_Superior.SuspendLayout();
            this.P_Lateral.SuspendLayout();
            this.groupMenu.SuspendLayout();
            this.tlpPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Cursor = System.Windows.Forms.Cursors.Default;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(1769, 153);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 30);
            this.label1.TabIndex = 6;
            this.label1.Text = "GÉNEROS";
            // 
            // checkedListBoxFiltros
            // 
            this.checkedListBoxFiltros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(3)))), ((int)(((byte)(14)))));
            this.checkedListBoxFiltros.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.checkedListBoxFiltros.CheckOnClick = true;
            this.checkedListBoxFiltros.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkedListBoxFiltros.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkedListBoxFiltros.ForeColor = System.Drawing.Color.LightGray;
            this.checkedListBoxFiltros.FormattingEnabled = true;
            this.checkedListBoxFiltros.Items.AddRange(new object[] {
            "Acción",
            "Aventura",
            "Animación",
            "Comedia",
            "Crimen",
            "Documental",
            "Drama",
            "Familia",
            "Fantasía",
            "Historia",
            "Terror",
            "Infantil",
            "Música",
            "Misterio",
            "Reality",
            "Romance",
            "Ciencia ficción",
            "Suspense",
            "Bélica",
            "Western"});
            this.checkedListBoxFiltros.Location = new System.Drawing.Point(6, 358);
            this.checkedListBoxFiltros.MultiColumn = true;
            this.checkedListBoxFiltros.Name = "checkedListBoxFiltros";
            this.checkedListBoxFiltros.Size = new System.Drawing.Size(245, 220);
            this.checkedListBoxFiltros.TabIndex = 0;
            // 
            // P_Superior
            // 
            this.P_Superior.BackColor = System.Drawing.Color.Transparent;
            this.P_Superior.Controls.Add(this.txtBuscar);
            this.P_Superior.Controls.Add(this.btnAgregar);
            this.P_Superior.Dock = System.Windows.Forms.DockStyle.Fill;
            this.P_Superior.Location = new System.Drawing.Point(273, 3);
            this.P_Superior.Name = "P_Superior";
            this.P_Superior.Size = new System.Drawing.Size(1648, 84);
            this.P_Superior.TabIndex = 1;
            // 
            // txtBuscar
            // 
            this.txtBuscar.BackColor = System.Drawing.Color.Black;
            this.txtBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscar.ForeColor = System.Drawing.Color.Transparent;
            this.txtBuscar.Location = new System.Drawing.Point(19, 27);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(779, 31);
            this.txtBuscar.TabIndex = 0;
            this.txtBuscar.TabStop = false;
            this.txtBuscar.TextChanged += new System.EventHandler(this.TxtBuscar_TextChanged);
            // 
            // btnAgregar
            // 
            this.btnAgregar.BackColor = System.Drawing.Color.Transparent;
            this.btnAgregar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnAgregar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregar.ForeColor = System.Drawing.Color.Coral;
            this.btnAgregar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAgregar.Location = new System.Drawing.Point(1362, 7);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(246, 70);
            this.btnAgregar.TabIndex = 6;
            this.btnAgregar.Text = "AGREGAR";
            this.btnAgregar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.BtnAgregar_Click);
            // 
            // P_Lateral
            // 
            this.P_Lateral.BackColor = System.Drawing.Color.Transparent;
            this.P_Lateral.Controls.Add(this.groupMenu);
            this.P_Lateral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.P_Lateral.Location = new System.Drawing.Point(3, 93);
            this.P_Lateral.Name = "P_Lateral";
            this.P_Lateral.Size = new System.Drawing.Size(264, 905);
            this.P_Lateral.TabIndex = 1;
            // 
            // groupMenu
            // 
            this.groupMenu.Controls.Add(this.btnSeries);
            this.groupMenu.Controls.Add(this.label2);
            this.groupMenu.Controls.Add(this.btnTodo);
            this.groupMenu.Controls.Add(this.btnConfiguracion);
            this.groupMenu.Controls.Add(this.btnPeliculas);
            this.groupMenu.Controls.Add(this.btnFiltro);
            this.groupMenu.Controls.Add(this.checkedListBoxFiltros);
            this.groupMenu.Controls.Add(this.label3);
            this.groupMenu.Location = new System.Drawing.Point(0, 0);
            this.groupMenu.Name = "groupMenu";
            this.groupMenu.Size = new System.Drawing.Size(264, 909);
            this.groupMenu.TabIndex = 2;
            this.groupMenu.TabStop = false;
            // 
            // btnSeries
            // 
            this.btnSeries.BackColor = System.Drawing.Color.Transparent;
            this.btnSeries.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSeries.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeries.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSeries.ForeColor = System.Drawing.Color.Coral;
            this.btnSeries.Image = global::Diseño.Properties.Resources.tv;
            this.btnSeries.Location = new System.Drawing.Point(24, 140);
            this.btnSeries.Name = "btnSeries";
            this.btnSeries.Size = new System.Drawing.Size(211, 64);
            this.btnSeries.TabIndex = 1;
            this.btnSeries.Text = "SERIES";
            this.btnSeries.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnSeries.UseVisualStyleBackColor = false;
            this.btnSeries.Click += new System.EventHandler(this.BtnSeries_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(108, 874);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "v.0.1";
            // 
            // btnTodo
            // 
            this.btnTodo.BackColor = System.Drawing.Color.Transparent;
            this.btnTodo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTodo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTodo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTodo.ForeColor = System.Drawing.Color.Coral;
            this.btnTodo.Location = new System.Drawing.Point(24, 237);
            this.btnTodo.Name = "btnTodo";
            this.btnTodo.Size = new System.Drawing.Size(211, 64);
            this.btnTodo.TabIndex = 5;
            this.btnTodo.Text = "TODO";
            this.btnTodo.UseVisualStyleBackColor = false;
            this.btnTodo.Click += new System.EventHandler(this.BtnTodo_Click);
            // 
            // btnConfiguracion
            // 
            this.btnConfiguracion.BackColor = System.Drawing.Color.Transparent;
            this.btnConfiguracion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnConfiguracion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfiguracion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfiguracion.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfiguracion.ForeColor = System.Drawing.Color.Coral;
            this.btnConfiguracion.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnConfiguracion.Location = new System.Drawing.Point(9, 781);
            this.btnConfiguracion.Name = "btnConfiguracion";
            this.btnConfiguracion.Size = new System.Drawing.Size(239, 58);
            this.btnConfiguracion.TabIndex = 2;
            this.btnConfiguracion.Text = "CONFIGURACIÓN";
            this.btnConfiguracion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConfiguracion.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnConfiguracion.UseVisualStyleBackColor = false;
            this.btnConfiguracion.Click += new System.EventHandler(this.BtnConfiguracion_Click);
            // 
            // btnPeliculas
            // 
            this.btnPeliculas.BackColor = System.Drawing.Color.Transparent;
            this.btnPeliculas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPeliculas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPeliculas.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPeliculas.ForeColor = System.Drawing.Color.Coral;
            this.btnPeliculas.Image = global::Diseño.Properties.Resources.film;
            this.btnPeliculas.Location = new System.Drawing.Point(24, 49);
            this.btnPeliculas.Name = "btnPeliculas";
            this.btnPeliculas.Size = new System.Drawing.Size(211, 63);
            this.btnPeliculas.TabIndex = 0;
            this.btnPeliculas.Text = "PELICULAS";
            this.btnPeliculas.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnPeliculas.UseVisualStyleBackColor = false;
            this.btnPeliculas.Click += new System.EventHandler(this.BtnPeliculas_Click);
            // 
            // btnFiltro
            // 
            this.btnFiltro.BackColor = System.Drawing.Color.Transparent;
            this.btnFiltro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnFiltro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltro.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFiltro.ForeColor = System.Drawing.Color.LightSlateGray;
            this.btnFiltro.Location = new System.Drawing.Point(46, 615);
            this.btnFiltro.Name = "btnFiltro";
            this.btnFiltro.Size = new System.Drawing.Size(154, 45);
            this.btnFiltro.TabIndex = 6;
            this.btnFiltro.Text = "APLICAR";
            this.btnFiltro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFiltro.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnFiltro.UseVisualStyleBackColor = false;
            this.btnFiltro.Click += new System.EventHandler(this.Button1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Cursor = System.Windows.Forms.Cursors.Default;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(96, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 30);
            this.label3.TabIndex = 7;
            this.label3.Text = "TIPO";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // tlpPrincipal
            // 
            this.tlpPrincipal.ColumnCount = 2;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 270F));
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Controls.Add(this.P_Superior, 1, 0);
            this.tlpPrincipal.Controls.Add(this.P_Lateral, 0, 1);
            this.tlpPrincipal.Controls.Add(this.P_Principal, 1, 1);
            this.tlpPrincipal.Controls.Add(this.pictureBox1, 0, 0);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.RowCount = 2;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Size = new System.Drawing.Size(1924, 1001);
            this.tlpPrincipal.TabIndex = 0;
            this.tlpPrincipal.Paint += new System.Windows.Forms.PaintEventHandler(this.tlpPrincipal_Paint);
            // 
            // P_Principal
            // 
            this.P_Principal.BackColor = System.Drawing.Color.Transparent;
            this.P_Principal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.P_Principal.Location = new System.Drawing.Point(273, 93);
            this.P_Principal.Name = "P_Principal";
            this.P_Principal.Size = new System.Drawing.Size(1648, 905);
            this.P_Principal.TabIndex = 2;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::Diseño.Properties.Resources.INCOCAPOC;
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(264, 84);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // FormInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.ClientSize = new System.Drawing.Size(1924, 1001);
            this.Controls.Add(this.tlpPrincipal);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormInicio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SeriesPelis";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Activated += new System.EventHandler(this.FormInicio_Activated);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.P_Superior.ResumeLayout(false);
            this.P_Superior.PerformLayout();
            this.P_Lateral.ResumeLayout(false);
            this.groupMenu.ResumeLayout(false);
            this.groupMenu.PerformLayout();
            this.tlpPrincipal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel P_Lateral;
        private System.Windows.Forms.GroupBox groupMenu;
        private System.Windows.Forms.Button btnSeries;
        private System.Windows.Forms.Button btnTodo;
        private System.Windows.Forms.Button btnConfiguracion;
        private System.Windows.Forms.Button btnPeliculas;
        private System.Windows.Forms.Button btnFiltro;
        private System.Windows.Forms.CheckedListBox checkedListBoxFiltros;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel P_Superior;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel P_Principal;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

