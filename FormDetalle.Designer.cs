
namespace Diseño
{
    partial class FormDetalle
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDetalle));
            this.P_Scroll = new Diseño.PanelSuave();
            this.P_Contenido = new Diseño.PanelSuave();
            this.lblTodosGeneros = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnVerTrailer = new System.Windows.Forms.Button();
            this.txtSinopsis = new System.Windows.Forms.TextBox();
            this.P_Portada = new Diseño.PanelFondo();
            this.picPortada = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblPuntaje = new System.Windows.Forms.Label();
            this.lblGenero = new System.Windows.Forms.Label();
            this.lblAnio = new System.Windows.Forms.Label();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.btnFavorito = new System.Windows.Forms.Button();
            this.P_Scroll.SuspendLayout();
            this.P_Contenido.SuspendLayout();
            this.P_Portada.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPortada)).BeginInit();
            this.SuspendLayout();
            // 
            // P_Scroll
            // 
            this.P_Scroll.AutoScroll = true;
            this.P_Scroll.BackColor = System.Drawing.Color.Transparent;
            this.P_Scroll.Controls.Add(this.P_Contenido);
            this.P_Scroll.Controls.Add(this.P_Portada);
            this.P_Scroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.P_Scroll.Location = new System.Drawing.Point(0, 0);
            this.P_Scroll.Name = "P_Scroll";
            this.P_Scroll.Size = new System.Drawing.Size(1914, 1000);
            this.P_Scroll.TabIndex = 0;
            // 
            // P_Contenido
            // 
            this.P_Contenido.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.P_Contenido.Controls.Add(this.lblTodosGeneros);
            this.P_Contenido.Controls.Add(this.label2);
            this.P_Contenido.Controls.Add(this.label1);
            this.P_Contenido.Controls.Add(this.btnEliminar);
            this.P_Contenido.Controls.Add(this.btnModificar);
            this.P_Contenido.Controls.Add(this.btnVerTrailer);
            this.P_Contenido.Controls.Add(this.txtSinopsis);
            this.P_Contenido.Location = new System.Drawing.Point(0, 1011);
            this.P_Contenido.Name = "P_Contenido";
            this.P_Contenido.Size = new System.Drawing.Size(1818, 768);
            this.P_Contenido.TabIndex = 0;
            // 
            // lblTodosGeneros
            // 
            this.lblTodosGeneros.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTodosGeneros.ForeColor = System.Drawing.SystemColors.Control;
            this.lblTodosGeneros.Location = new System.Drawing.Point(544, 328);
            this.lblTodosGeneros.Name = "lblTodosGeneros";
            this.lblTodosGeneros.Size = new System.Drawing.Size(807, 69);
            this.lblTodosGeneros.TabIndex = 17;
            this.lblTodosGeneros.Text = "label3";
            this.lblTodosGeneros.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(856, 281);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(181, 47);
            this.label2.TabIndex = 16;
            this.label2.Text = "GENEROS";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(856, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 47);
            this.label1.TabIndex = 11;
            this.label1.Text = "SINOPSIS";
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.Transparent;
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.btnEliminar.Image = global::Diseño.Properties.Resources.ico_borrar_blanco;
            this.btnEliminar.Location = new System.Drawing.Point(961, 683);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(213, 59);
            this.btnEliminar.TabIndex = 14;
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEliminar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.Button1_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.BackColor = System.Drawing.Color.Transparent;
            this.btnModificar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModificar.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModificar.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.btnModificar.Image = global::Diseño.Properties.Resources.ico_editar_blanco;
            this.btnModificar.Location = new System.Drawing.Point(718, 683);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(213, 59);
            this.btnModificar.TabIndex = 13;
            this.btnModificar.Text = "EDITAR";
            this.btnModificar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnModificar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.BtnModificar_Click);
            // 
            // btnVerTrailer
            // 
            this.btnVerTrailer.BackColor = System.Drawing.Color.Transparent;
            this.btnVerTrailer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerTrailer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerTrailer.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerTrailer.ForeColor = System.Drawing.Color.Maroon;
            this.btnVerTrailer.Image = global::Diseño.Properties.Resources.ico_play_blanco;
            this.btnVerTrailer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVerTrailer.Location = new System.Drawing.Point(819, 506);
            this.btnVerTrailer.Name = "btnVerTrailer";
            this.btnVerTrailer.Size = new System.Drawing.Size(244, 65);
            this.btnVerTrailer.TabIndex = 12;
            this.btnVerTrailer.Text = "VER TRAILER";
            this.btnVerTrailer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnVerTrailer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnVerTrailer.UseVisualStyleBackColor = false;
            this.btnVerTrailer.Click += new System.EventHandler(this.BtnVerTrailer_Click_1);
            // 
            // txtSinopsis
            // 
            this.txtSinopsis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtSinopsis.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSinopsis.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSinopsis.ForeColor = System.Drawing.SystemColors.Control;
            this.txtSinopsis.Location = new System.Drawing.Point(249, 133);
            this.txtSinopsis.Multiline = true;
            this.txtSinopsis.Name = "txtSinopsis";
            this.txtSinopsis.ReadOnly = true;
            this.txtSinopsis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSinopsis.Size = new System.Drawing.Size(1408, 120);
            this.txtSinopsis.TabIndex = 15;
            this.txtSinopsis.TabStop = false;
            // 
            // P_Portada
            // 
            this.P_Portada.Controls.Add(this.picPortada);
            this.P_Portada.Controls.Add(this.lblTitulo);
            this.P_Portada.Controls.Add(this.lblEstado);
            this.P_Portada.Controls.Add(this.lblTipo);
            this.P_Portada.Controls.Add(this.lblPuntaje);
            this.P_Portada.Controls.Add(this.lblGenero);
            this.P_Portada.Controls.Add(this.lblAnio);
            this.P_Portada.Controls.Add(this.lblCategoria);
            this.P_Portada.Controls.Add(this.btnFavorito);
            this.P_Portada.Fondo = null;
            this.P_Portada.Location = new System.Drawing.Point(0, 0);
            this.P_Portada.Name = "P_Portada";
            this.P_Portada.Size = new System.Drawing.Size(1902, 1011);
            this.P_Portada.TabIndex = 0;
            // 
            // picPortada
            // 
            this.picPortada.Location = new System.Drawing.Point(119, 241);
            this.picPortada.Name = "picPortada";
            this.picPortada.Size = new System.Drawing.Size(300, 500);
            this.picPortada.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picPortada.TabIndex = 1;
            this.picPortada.TabStop = false;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(417, 315);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(130, 47);
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "TITULO";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.BackColor = System.Drawing.Color.Transparent;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.ForeColor = System.Drawing.Color.White;
            this.lblEstado.Location = new System.Drawing.Point(113, 744);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(101, 32);
            this.lblEstado.TabIndex = 3;
            this.lblEstado.Text = "ESTADO";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.BackColor = System.Drawing.Color.Transparent;
            this.lblTipo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipo.ForeColor = System.Drawing.Color.White;
            this.lblTipo.Location = new System.Drawing.Point(1394, 925);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(65, 32);
            this.lblTipo.TabIndex = 5;
            this.lblTipo.Text = "TIPO";
            // 
            // lblPuntaje
            // 
            this.lblPuntaje.AutoSize = true;
            this.lblPuntaje.BackColor = System.Drawing.Color.Transparent;
            this.lblPuntaje.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPuntaje.ForeColor = System.Drawing.Color.White;
            this.lblPuntaje.Location = new System.Drawing.Point(339, 744);
            this.lblPuntaje.Name = "lblPuntaje";
            this.lblPuntaje.Size = new System.Drawing.Size(110, 32);
            this.lblPuntaje.TabIndex = 8;
            this.lblPuntaje.Text = "PUNTAJE";
            // 
            // lblGenero
            // 
            this.lblGenero.AutoSize = true;
            this.lblGenero.BackColor = System.Drawing.Color.Transparent;
            this.lblGenero.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenero.ForeColor = System.Drawing.Color.White;
            this.lblGenero.Location = new System.Drawing.Point(1718, 925);
            this.lblGenero.Name = "lblGenero";
            this.lblGenero.Size = new System.Drawing.Size(105, 32);
            this.lblGenero.TabIndex = 7;
            this.lblGenero.Text = "GENERO";
            // 
            // lblAnio
            // 
            this.lblAnio.AutoSize = true;
            this.lblAnio.BackColor = System.Drawing.Color.Transparent;
            this.lblAnio.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnio.ForeColor = System.Drawing.Color.White;
            this.lblAnio.Location = new System.Drawing.Point(419, 379);
            this.lblAnio.Name = "lblAnio";
            this.lblAnio.Size = new System.Drawing.Size(66, 32);
            this.lblAnio.TabIndex = 6;
            this.lblAnio.Text = "AÑO";
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.BackColor = System.Drawing.Color.Transparent;
            this.lblCategoria.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategoria.ForeColor = System.Drawing.Color.White;
            this.lblCategoria.Location = new System.Drawing.Point(1540, 925);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(137, 32);
            this.lblCategoria.TabIndex = 9;
            this.lblCategoria.Text = "CATEGORIA";
            // 
            // btnFavorito
            // 
            this.btnFavorito.BackColor = System.Drawing.Color.Transparent;
            this.btnFavorito.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFavorito.FlatAppearance.BorderSize = 0;
            this.btnFavorito.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorito.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFavorito.ForeColor = System.Drawing.Color.Maroon;
            this.btnFavorito.Location = new System.Drawing.Point(425, 241);
            this.btnFavorito.Name = "btnFavorito";
            this.btnFavorito.Size = new System.Drawing.Size(48, 48);
            this.btnFavorito.TabIndex = 10;
            this.btnFavorito.UseVisualStyleBackColor = false;
            this.btnFavorito.Click += new System.EventHandler(this.BtnFavorito_Click);
            // 
            // FormDetalle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(3)))), ((int)(((byte)(10)))));
            this.ClientSize = new System.Drawing.Size(1914, 1000);
            this.Controls.Add(this.P_Scroll);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormDetalle";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FormDetalle";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormDetalle_Load_1);
            this.P_Scroll.ResumeLayout(false);
            this.P_Contenido.ResumeLayout(false);
            this.P_Contenido.PerformLayout();
            this.P_Portada.ResumeLayout(false);
            this.P_Portada.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPortada)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Diseño.PanelSuave P_Scroll;
        private Diseño.PanelSuave P_Contenido;
        private Diseño.PanelFondo P_Portada;
        private System.Windows.Forms.PictureBox picPortada;
        private System.Windows.Forms.Label lblPuntaje;
        private System.Windows.Forms.Label lblGenero;
        private System.Windows.Forms.Label lblAnio;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnVerTrailer;
        private System.Windows.Forms.TextBox txtSinopsis;
        private System.Windows.Forms.Button btnFavorito;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTodosGeneros;
        private System.Windows.Forms.Label label2;
    }
}