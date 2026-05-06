namespace MediaEscolar
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtN1 = new TextBox();
            txtN2 = new TextBox();
            txtN3 = new TextBox();
            txtMedia = new TextBox();
            txtSituacao = new TextBox();
            btnCalcular = new Button();
            btnLimpar = new Button();
            lblN1 = new Label();
            lblN2 = new Label();
            lblN3 = new Label();
            lblMedia = new Label();
            lblSituacao = new Label();
            lblMaiorNotaCaption = new Label();
            lblMaiorNotaValue = new Label();
            SuspendLayout();
            // 
            // txtN1
            // 
            txtN1.Location = new Point(144, 32);
            txtN1.Name = "txtN1";
            txtN1.Size = new Size(120, 23);
            txtN1.TabIndex = 0;
            // 
            // txtN2
            // 
            txtN2.Location = new Point(144, 68);
            txtN2.Name = "txtN2";
            txtN2.Size = new Size(120, 23);
            txtN2.TabIndex = 1;
            // 
            // txtN3
            // 
            txtN3.Location = new Point(144, 104);
            txtN3.Name = "txtN3";
            txtN3.Size = new Size(120, 23);
            txtN3.TabIndex = 2;
            // 
            // txtMedia
            // 
            txtMedia.Location = new Point(144, 168);
            txtMedia.Name = "txtMedia";
            txtMedia.ReadOnly = true;
            txtMedia.Size = new Size(120, 23);
            txtMedia.TabIndex = 6;
            // 
            // txtSituacao
            // 
            txtSituacao.Location = new Point(144, 204);
            txtSituacao.Name = "txtSituacao";
            txtSituacao.ReadOnly = true;
            txtSituacao.Size = new Size(120, 23);
            txtSituacao.TabIndex = 7;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(144, 136);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(120, 23);
            btnCalcular.TabIndex = 3;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(144, 276);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(120, 23);
            btnLimpar.TabIndex = 5;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // lblN1
            // 
            lblN1.AutoSize = true;
            lblN1.Location = new Point(32, 35);
            lblN1.Name = "lblN1";
            lblN1.Size = new Size(25, 15);
            lblN1.TabIndex = 8;
            lblN1.Text = "N1";
            // 
            // lblN2
            // 
            lblN2.AutoSize = true;
            lblN2.Location = new Point(32, 71);
            lblN2.Name = "lblN2";
            lblN2.Size = new Size(25, 15);
            lblN2.TabIndex = 9;
            lblN2.Text = "N2";
            // 
            // lblN3
            // 
            lblN3.AutoSize = true;
            lblN3.Location = new Point(32, 107);
            lblN3.Name = "lblN3";
            lblN3.Size = new Size(25, 15);
            lblN3.TabIndex = 10;
            lblN3.Text = "N3";
            // 
            // lblMedia
            // 
            lblMedia.AutoSize = true;
            lblMedia.Location = new Point(32, 171);
            lblMedia.Name = "lblMedia";
            lblMedia.Size = new Size(41, 15);
            lblMedia.TabIndex = 11;
            lblMedia.Text = "Média";
            // 
            // lblSituacao
            // 
            lblSituacao.AutoSize = true;
            lblSituacao.Location = new Point(32, 207);
            lblSituacao.Name = "lblSituacao";
            lblSituacao.Size = new Size(54, 15);
            lblSituacao.TabIndex = 12;
            lblSituacao.Text = "Situação";
            // 
            // lblMaiorNotaCaption
            // 
            lblMaiorNotaCaption.AutoSize = true;
            lblMaiorNotaCaption.Location = new Point(32, 244);
            lblMaiorNotaCaption.Name = "lblMaiorNotaCaption";
            lblMaiorNotaCaption.Size = new Size(70, 15);
            lblMaiorNotaCaption.TabIndex = 13;
            lblMaiorNotaCaption.Text = "Maior Nota";
            // 
            // lblMaiorNotaValue
            // 
            lblMaiorNotaValue.AutoSize = true;
            lblMaiorNotaValue.Location = new Point(144, 244);
            lblMaiorNotaValue.Name = "lblMaiorNotaValue";
            lblMaiorNotaValue.Size = new Size(0, 15);
            lblMaiorNotaValue.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 340);
            Controls.Add(lblMaiorNotaValue);
            Controls.Add(lblMaiorNotaCaption);
            Controls.Add(lblSituacao);
            Controls.Add(lblMedia);
            Controls.Add(lblN3);
            Controls.Add(lblN2);
            Controls.Add(lblN1);
            Controls.Add(btnLimpar);
            Controls.Add(btnCalcular);
            Controls.Add(txtSituacao);
            Controls.Add(txtMedia);
            Controls.Add(txtN3);
            Controls.Add(txtN2);
            Controls.Add(txtN1);
            Name = "Form1";
            Text = "Cálculo de Média Escolar";
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox txtN1;
        private TextBox txtN2;
        private TextBox txtN3;
        private TextBox txtMedia;
        private TextBox txtSituacao;
        private Button btnCalcular;
        private Button btnLimpar;
        private Label lblN1;
        private Label lblN2;
        private Label lblN3;
        private Label lblMedia;
        private Label lblSituacao;
        private Label lblMaiorNotaCaption;
        private Label lblMaiorNotaValue;
        #endregion
    }
}
