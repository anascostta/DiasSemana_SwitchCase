namespace DiaSemana
{
    partial class frmDiaDaSemana
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblDia = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.txtEntradaUsuario = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblDia
            // 
            this.lblDia.AutoSize = true;
            this.lblDia.Font = new System.Drawing.Font("Nirmala UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDia.Location = new System.Drawing.Point(82, 59);
            this.lblDia.Name = "lblDia";
            this.lblDia.Size = new System.Drawing.Size(370, 38);
            this.lblDia.TabIndex = 0;
            this.lblDia.Text = "Digite um número de 1 a 7";
            // 
            // lblResult
            // 
            this.lblResult.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResult.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblResult.Location = new System.Drawing.Point(106, 203);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(304, 51);
            this.lblResult.TabIndex = 1;
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtEntradaUsuario
            // 
            this.txtEntradaUsuario.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtEntradaUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEntradaUsuario.Font = new System.Drawing.Font("Nirmala UI", 11F);
            this.txtEntradaUsuario.Location = new System.Drawing.Point(106, 124);
            this.txtEntradaUsuario.Multiline = true;
            this.txtEntradaUsuario.Name = "txtEntradaUsuario";
            this.txtEntradaUsuario.Size = new System.Drawing.Size(304, 47);
            this.txtEntradaUsuario.TabIndex = 2;
            this.txtEntradaUsuario.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEntradaUsuario.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEntradaUsuario_KeyPress);
            // 
            // frmDiaDaSemana
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(521, 329);
            this.Controls.Add(this.txtEntradaUsuario);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblDia);
            this.Name = "frmDiaDaSemana";
            this.Text = "Dia da Semana";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDia;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtEntradaUsuario;
    }
}

