
namespace Diseño
{
    partial class UC_Configuracion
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

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btnLimpiarCache = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblEstadoCache = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnImportarBD = new System.Windows.Forms.Button();
            this.btnExportarBD = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnCambiarTema = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(459, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 13);
            this.label1.TabIndex = 1;
            // 
            // btnLimpiarCache
            // 
            this.btnLimpiarCache.BackColor = System.Drawing.Color.Transparent;
            this.btnLimpiarCache.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiarCache.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiarCache.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiarCache.ForeColor = System.Drawing.Color.Coral;
            this.btnLimpiarCache.Location = new System.Drawing.Point(680, 152);
            this.btnLimpiarCache.Name = "btnLimpiarCache";
            this.btnLimpiarCache.Size = new System.Drawing.Size(169, 59);
            this.btnLimpiarCache.TabIndex = 2;
            this.btnLimpiarCache.Text = "LIMPIAR";
            this.btnLimpiarCache.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLimpiarCache.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnLimpiarCache.UseVisualStyleBackColor = false;
            this.btnLimpiarCache.Click += new System.EventHandler(this.btnLimpiarCache_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox5);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Location = new System.Drawing.Point(3, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1597, 862);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Cursor = System.Windows.Forms.Cursors.Default;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.SystemColors.Control;
            this.label12.Location = new System.Drawing.Point(0, 18);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(227, 37);
            this.label12.TabIndex = 11;
            this.label12.Text = "CONFIGURACIÓN";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.btnLimpiarCache);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.lblEstadoCache);
            this.groupBox4.Location = new System.Drawing.Point(18, 60);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(1560, 241);
            this.groupBox4.TabIndex = 9;
            this.groupBox4.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Cursor = System.Windows.Forms.Cursors.Default;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.Control;
            this.label8.Location = new System.Drawing.Point(526, 72);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(494, 21);
            this.label8.TabIndex = 10;
            this.label8.Text = "Espacio de archivos temporales almacenados en memoria (imágenes).";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Cursor = System.Windows.Forms.Cursors.Default;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.Control;
            this.label5.Location = new System.Drawing.Point(654, 115);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(151, 21);
            this.label5.TabIndex = 9;
            this.label5.Text = "ESPACIO EN CACHÉ:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Cursor = System.Windows.Forms.Cursors.Default;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(727, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 30);
            this.label2.TabIndex = 8;
            this.label2.Text = "CACHÉ";
            // 
            // lblEstadoCache
            // 
            this.lblEstadoCache.AutoSize = true;
            this.lblEstadoCache.BackColor = System.Drawing.Color.Transparent;
            this.lblEstadoCache.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblEstadoCache.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoCache.ForeColor = System.Drawing.SystemColors.Control;
            this.lblEstadoCache.Location = new System.Drawing.Point(800, 115);
            this.lblEstadoCache.Name = "lblEstadoCache";
            this.lblEstadoCache.Size = new System.Drawing.Size(69, 21);
            this.lblEstadoCache.TabIndex = 7;
            this.lblEstadoCache.Text = "1000MB";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Controls.Add(this.label6);
            this.groupBox5.Controls.Add(this.label4);
            this.groupBox5.Controls.Add(this.btnImportarBD);
            this.groupBox5.Controls.Add(this.btnExportarBD);
            this.groupBox5.Location = new System.Drawing.Point(18, 307);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(1560, 256);
            this.groupBox5.TabIndex = 10;
            this.groupBox5.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Cursor = System.Windows.Forms.Cursors.Default;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.Control;
            this.label9.Location = new System.Drawing.Point(573, 63);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(386, 21);
            this.label9.TabIndex = 11;
            this.label9.Text = "Totalidad de peliculas y series cargadas en la memoria.";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Cursor = System.Windows.Forms.Cursors.Default;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.Control;
            this.label6.Location = new System.Drawing.Point(640, 110);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(279, 21);
            this.label6.TabIndex = 10;
            this.label6.Text = "GUARDAR O CARGAR BASE DE DATOS";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Cursor = System.Windows.Forms.Cursors.Default;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.Control;
            this.label4.Location = new System.Drawing.Point(706, 24);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 30);
            this.label4.TabIndex = 9;
            this.label4.Text = "CATÁLOGO";
            // 
            // btnImportarBD
            // 
            this.btnImportarBD.BackColor = System.Drawing.Color.Transparent;
            this.btnImportarBD.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImportarBD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportarBD.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImportarBD.ForeColor = System.Drawing.Color.Coral;
            this.btnImportarBD.Location = new System.Drawing.Point(787, 156);
            this.btnImportarBD.Name = "btnImportarBD";
            this.btnImportarBD.Size = new System.Drawing.Size(195, 63);
            this.btnImportarBD.TabIndex = 10;
            this.btnImportarBD.Text = "IMPORTAR";
            this.btnImportarBD.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnImportarBD.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnImportarBD.UseVisualStyleBackColor = false;
            this.btnImportarBD.Click += new System.EventHandler(this.btnImportarBD_Click);
            // 
            // btnExportarBD
            // 
            this.btnExportarBD.BackColor = System.Drawing.Color.Transparent;
            this.btnExportarBD.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportarBD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarBD.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportarBD.ForeColor = System.Drawing.Color.Coral;
            this.btnExportarBD.Location = new System.Drawing.Point(559, 156);
            this.btnExportarBD.Name = "btnExportarBD";
            this.btnExportarBD.Size = new System.Drawing.Size(195, 63);
            this.btnExportarBD.TabIndex = 9;
            this.btnExportarBD.Text = "EXPORTAR";
            this.btnExportarBD.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportarBD.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnExportarBD.UseVisualStyleBackColor = false;
            this.btnExportarBD.Click += new System.EventHandler(this.btnExportarBD_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnCambiarTema);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.SystemColors.Control;
            this.groupBox2.Location = new System.Drawing.Point(18, 569);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1560, 225);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            // 
            // btnCambiarTema
            // 
            this.btnCambiarTema.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCambiarTema.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCambiarTema.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCambiarTema.Location = new System.Drawing.Point(623, 124);
            this.btnCambiarTema.Name = "btnCambiarTema";
            this.btnCambiarTema.Size = new System.Drawing.Size(306, 63);
            this.btnCambiarTema.TabIndex = 14;
            this.btnCambiarTema.Text = "PONER MODO OSCURO";
            this.btnCambiarTema.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCambiarTema.UseVisualStyleBackColor = true;
            this.btnCambiarTema.Click += new System.EventHandler(this.btnCambiarTema_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Cursor = System.Windows.Forms.Cursors.Default;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.Control;
            this.label10.Location = new System.Drawing.Point(631, 72);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(288, 21);
            this.label10.TabIndex = 12;
            this.label10.Text = "Colores preestablecidos de la aplicación.";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Cursor = System.Windows.Forms.Cursors.Default;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.Control;
            this.label7.Location = new System.Drawing.Point(706, 29);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(131, 30);
            this.label7.TabIndex = 11;
            this.label7.Text = "APARIENCIA";
            // 
            // UC_Configuracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "UC_Configuracion";
            this.Size = new System.Drawing.Size(1603, 865);
            this.Load += new System.EventHandler(this.UC_Configuracion_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLimpiarCache;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btnImportarBD;
        private System.Windows.Forms.Button btnExportarBD;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblEstadoCache;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnCambiarTema;
    }
}
