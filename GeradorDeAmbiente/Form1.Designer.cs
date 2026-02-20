namespace GeradorDeAmbiente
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
            txtCliente = new TextBox();
            txtPosto = new TextBox();
            txtFinalidadeRG = new TextBox();
            txtFinalidadeCPF = new TextBox();
            txtFinalidadeSOAP = new TextBox();
            txtFluxo = new TextBox();
            btnCriar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            cmbAmbiente = new ComboBox();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtCliente
            // 
            txtCliente.AccessibleDescription = "";
            txtCliente.AccessibleName = "";
            txtCliente.Location = new Point(91, 102);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(208, 23);
            txtCliente.TabIndex = 0;
            txtCliente.TextChanged += txtCliente_TextChanged;
            // 
            // txtPosto
            // 
            txtPosto.Location = new Point(91, 173);
            txtPosto.Name = "txtPosto";
            txtPosto.Size = new Size(208, 23);
            txtPosto.TabIndex = 1;
            // 
            // txtFinalidadeRG
            // 
            txtFinalidadeRG.Location = new Point(91, 216);
            txtFinalidadeRG.Name = "txtFinalidadeRG";
            txtFinalidadeRG.Size = new Size(208, 23);
            txtFinalidadeRG.TabIndex = 2;
            txtFinalidadeRG.Text = "Emissão de RG";
            // 
            // txtFinalidadeCPF
            // 
            txtFinalidadeCPF.Location = new Point(91, 274);
            txtFinalidadeCPF.Name = "txtFinalidadeCPF";
            txtFinalidadeCPF.Size = new Size(208, 23);
            txtFinalidadeCPF.TabIndex = 3;
            txtFinalidadeCPF.Text = "Emissão de CNH";
            // 
            // txtFinalidadeSOAP
            // 
            txtFinalidadeSOAP.Location = new Point(91, 333);
            txtFinalidadeSOAP.Name = "txtFinalidadeSOAP";
            txtFinalidadeSOAP.Size = new Size(208, 23);
            txtFinalidadeSOAP.TabIndex = 4;
            txtFinalidadeSOAP.Text = "Emissão de CNH -soap";
            // 
            // txtFluxo
            // 
            txtFluxo.Location = new Point(91, 392);
            txtFluxo.Name = "txtFluxo";
            txtFluxo.Size = new Size(208, 23);
            txtFluxo.TabIndex = 5;
            txtFluxo.Text = "Fluxo de captura";
            txtFluxo.TextChanged += txtFluxo_TextChanged;
            // 
            // btnCriar
            // 
            btnCriar.Location = new Point(520, 149);
            btnCriar.Name = "btnCriar";
            btnCriar.Size = new Size(130, 78);
            btnCriar.TabIndex = 6;
            btnCriar.Text = "Popular banco ";
            btnCriar.UseVisualStyleBackColor = true;
            btnCriar.Click += btnCriar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(91, 84);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 7;
            label1.Text = "Cliente:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(91, 155);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 8;
            label2.Text = "Posto:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(91, 198);
            label3.Name = "label3";
            label3.Size = new Size(162, 15);
            label3.TabIndex = 9;
            label3.Text = "Finalidade presquisa com RG:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(91, 256);
            label4.Name = "label4";
            label4.Size = new Size(164, 15);
            label4.TabIndex = 10;
            label4.Text = "Finalidade pesquisa com CPF:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(91, 315);
            label5.Name = "label5";
            label5.Size = new Size(198, 15);
            label5.TabIndex = 11;
            label5.Text = "finalidade pesquisa com CPF (soap):";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(91, 374);
            label6.Name = "label6";
            label6.Size = new Size(97, 15);
            label6.TabIndex = 12;
            label6.Text = "Fluxo de captura:";
            // 
            // cmbAmbiente
            // 
            cmbAmbiente.FormattingEnabled = true;
            cmbAmbiente.Location = new Point(667, 12);
            cmbAmbiente.Name = "cmbAmbiente";
            cmbAmbiente.Size = new Size(121, 23);
            cmbAmbiente.TabIndex = 13;
            cmbAmbiente.SelectedIndexChanged += cmbAmbiente_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonFace;
            panel1.Controls.Add(cmbAmbiente);
            panel1.ForeColor = SystemColors.Highlight;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(799, 55);
            panel1.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCriar);
            Controls.Add(txtFluxo);
            Controls.Add(txtFinalidadeSOAP);
            Controls.Add(txtFinalidadeCPF);
            Controls.Add(txtFinalidadeRG);
            Controls.Add(txtPosto);
            Controls.Add(txtCliente);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCliente;
        private TextBox txtPosto;
        private TextBox txtFinalidadeRG;
        private TextBox txtFinalidadeCPF;
        private TextBox txtFinalidadeSOAP;
        private TextBox txtFluxo;
        private Button btnCriar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox cmbAmbiente;
        private Panel panel1;
    }
}
