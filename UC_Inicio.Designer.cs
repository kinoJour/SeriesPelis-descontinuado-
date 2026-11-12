
namespace Diseño
{
    partial class UC_Inicio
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
            this.P_Anime = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.flpAnime = new System.Windows.Forms.FlowLayoutPanel();
            this.flpLiveAction = new System.Windows.Forms.FlowLayoutPanel();
            this.flpFavoritos = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // P_Anime
            // 
            this.P_Anime.AutoSize = true;
            this.P_Anime.Font = new System.Drawing.Font("Rubik", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.P_Anime.ForeColor = System.Drawing.Color.White;
            this.P_Anime.Location = new System.Drawing.Point(-5, 0);
            this.P_Anime.Name = "P_Anime";
            this.P_Anime.Size = new System.Drawing.Size(72, 23);
            this.P_Anime.TabIndex = 9;
            this.P_Anime.Text = "ANIME";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Rubik", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(-5, 287);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 23);
            this.label1.TabIndex = 11;
            this.label1.Text = "LIVE ACTION";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Rubik", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(-5, 577);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 23);
            this.label2.TabIndex = 13;
            this.label2.Text = "FAVORITOS";
            // 
            // flpAnime
            // 
            this.flpAnime.AutoScroll = true;
            this.flpAnime.Location = new System.Drawing.Point(0, 21);
            this.flpAnime.Name = "flpAnime";
            this.flpAnime.Size = new System.Drawing.Size(1600, 263);
            this.flpAnime.TabIndex = 0;
            this.flpAnime.WrapContents = false;
            this.flpAnime.Paint += new System.Windows.Forms.PaintEventHandler(this.flpAnime_Paint);
            // 
            // flpLiveAction
            // 
            this.flpLiveAction.AutoScroll = true;
            this.flpLiveAction.Location = new System.Drawing.Point(0, 312);
            this.flpLiveAction.Name = "flpLiveAction";
            this.flpLiveAction.Size = new System.Drawing.Size(1600, 263);
            this.flpLiveAction.TabIndex = 1;
            this.flpLiveAction.WrapContents = false;
            // 
            // flpFavoritos
            // 
            this.flpFavoritos.AutoScroll = true;
            this.flpFavoritos.Location = new System.Drawing.Point(0, 602);
            this.flpFavoritos.Name = "flpFavoritos";
            this.flpFavoritos.Size = new System.Drawing.Size(1600, 263);
            this.flpFavoritos.TabIndex = 2;
            this.flpFavoritos.WrapContents = false;
            // 
            // UC_Inicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.flpFavoritos);
            this.Controls.Add(this.flpLiveAction);
            this.Controls.Add(this.flpAnime);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.P_Anime);
            this.Name = "UC_Inicio";
            this.Size = new System.Drawing.Size(1600, 865);
            this.Load += new System.EventHandler(this.UC_Inicio_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label P_Anime;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.FlowLayoutPanel flpAnime;
        private System.Windows.Forms.FlowLayoutPanel flpLiveAction;
        private System.Windows.Forms.FlowLayoutPanel flpFavoritos;
    }
}
