namespace Supervisor
{
    partial class FormConfig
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
            this.DataCallAtual = new System.Windows.Forms.GroupBox();
            this.APIMode = new System.Windows.Forms.Label();
            this.EndBaixo = new System.Windows.Forms.Label();
            this.EndAlto = new System.Windows.Forms.Label();
            this.DataCall = new System.Windows.Forms.GroupBox();
            this.ConectarPortaCOM = new System.Windows.Forms.Button();
            this.comboBoxPortaCOM = new System.Windows.Forms.ComboBox();
            this.groupBoxRedeZB = new System.Windows.Forms.GroupBox();
            this.ConfigRedeZB = new System.Windows.Forms.Button();
            this.RedeZB = new System.Windows.Forms.Label();
            this.EntradaRedeZB = new System.Windows.Forms.TextBox();
            this.groupBoxNodeIdentifier = new System.Windows.Forms.GroupBox();
            this.ConfigNodeIdentifier = new System.Windows.Forms.Button();
            this.NodeIdentifierAtual = new System.Windows.Forms.Label();
            this.EntradaNodeIdentifier = new System.Windows.Forms.TextBox();
            this.groupBoxDiagnostico = new System.Windows.Forms.GroupBox();
            this.progressOperacao = new System.Windows.Forms.ProgressBar();
            this.labelStatusOperacao = new System.Windows.Forms.Label();
            this.LabelModoComunicacao = new System.Windows.Forms.Label();
            this.txtDiagnostico = new System.Windows.Forms.TextBox();
            this.DataCallAtual.SuspendLayout();
            this.DataCall.SuspendLayout();
            this.groupBoxRedeZB.SuspendLayout();
            this.groupBoxNodeIdentifier.SuspendLayout();
            this.groupBoxDiagnostico.SuspendLayout();
            this.SuspendLayout();
            // 
            // DataCallAtual
            // 
            this.DataCallAtual.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DataCallAtual.AutoSize = true;
            this.DataCallAtual.Controls.Add(this.APIMode);
            this.DataCallAtual.Controls.Add(this.EndBaixo);
            this.DataCallAtual.Controls.Add(this.EndAlto);
            this.DataCallAtual.Location = new System.Drawing.Point(12, 12);
            this.DataCallAtual.Name = "DataCallAtual";
            this.DataCallAtual.Size = new System.Drawing.Size(404, 75);
            this.DataCallAtual.TabIndex = 0;
            this.DataCallAtual.TabStop = false;
            this.DataCallAtual.Text = "DataCall Atual";
            // 
            // APIMode
            // 
            this.APIMode.AutoSize = true;
            this.APIMode.Location = new System.Drawing.Point(307, 35);
            this.APIMode.Name = "APIMode";
            this.APIMode.Size = new System.Drawing.Size(42, 13);
            this.APIMode.TabIndex = 2;
            this.APIMode.Text = "AP: N/A";
            // 
            // EndBaixo
            // 
            this.EndBaixo.AutoSize = true;
            this.EndBaixo.Location = new System.Drawing.Point(105, 35);
            this.EndBaixo.Name = "EndBaixo";
            this.EndBaixo.Size = new System.Drawing.Size(27, 13);
            this.EndBaixo.TabIndex = 1;
            this.EndBaixo.Text = "N/A";
            // 
            // EndAlto
            // 
            this.EndAlto.AutoSize = true;
            this.EndAlto.Location = new System.Drawing.Point(9, 35);
            this.EndAlto.Name = "EndAlto";
            this.EndAlto.Size = new System.Drawing.Size(27, 13);
            this.EndAlto.TabIndex = 0;
            this.EndAlto.Text = "N/A";
            // 
            // DataCall
            // 
            this.DataCall.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DataCall.AutoSize = true;
            this.DataCall.Controls.Add(this.ConectarPortaCOM);
            this.DataCall.Controls.Add(this.comboBoxPortaCOM);
            this.DataCall.Location = new System.Drawing.Point(12, 93);
            this.DataCall.Name = "DataCall";
            this.DataCall.Size = new System.Drawing.Size(404, 75);
            this.DataCall.TabIndex = 1;
            this.DataCall.TabStop = false;
            this.DataCall.Text = "DataCall";
            // 
            // ConectarPortaCOM
            // 
            this.ConectarPortaCOM.Location = new System.Drawing.Point(312, 31);
            this.ConectarPortaCOM.Name = "ConectarPortaCOM";
            this.ConectarPortaCOM.Size = new System.Drawing.Size(75, 23);
            this.ConectarPortaCOM.TabIndex = 1;
            this.ConectarPortaCOM.Text = "Conectar";
            this.ConectarPortaCOM.UseVisualStyleBackColor = true;
            // 
            // comboBoxPortaCOM
            // 
            this.comboBoxPortaCOM.FormattingEnabled = true;
            this.comboBoxPortaCOM.Location = new System.Drawing.Point(23, 33);
            this.comboBoxPortaCOM.Name = "comboBoxPortaCOM";
            this.comboBoxPortaCOM.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.comboBoxPortaCOM.Size = new System.Drawing.Size(283, 21);
            this.comboBoxPortaCOM.TabIndex = 0;
            // 
            // groupBoxRedeZB
            // 
            this.groupBoxRedeZB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxRedeZB.AutoSize = true;
            this.groupBoxRedeZB.Controls.Add(this.ConfigRedeZB);
            this.groupBoxRedeZB.Controls.Add(this.RedeZB);
            this.groupBoxRedeZB.Controls.Add(this.EntradaRedeZB);
            this.groupBoxRedeZB.Location = new System.Drawing.Point(12, 174);
            this.groupBoxRedeZB.Name = "groupBoxRedeZB";
            this.groupBoxRedeZB.Size = new System.Drawing.Size(404, 75);
            this.groupBoxRedeZB.TabIndex = 2;
            this.groupBoxRedeZB.TabStop = false;
            this.groupBoxRedeZB.Text = "Rede ZIGBEE";
            // 
            // ConfigRedeZB
            // 
            this.ConfigRedeZB.Location = new System.Drawing.Point(312, 27);
            this.ConfigRedeZB.Name = "ConfigRedeZB";
            this.ConfigRedeZB.Size = new System.Drawing.Size(75, 23);
            this.ConfigRedeZB.TabIndex = 2;
            this.ConfigRedeZB.Text = "Configurar";
            this.ConfigRedeZB.UseVisualStyleBackColor = true;
            // 
            // RedeZB
            // 
            this.RedeZB.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.RedeZB.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RedeZB.ForeColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.RedeZB.Location = new System.Drawing.Point(155, 27);
            this.RedeZB.Name = "RedeZB";
            this.RedeZB.Size = new System.Drawing.Size(100, 23);
            this.RedeZB.TabIndex = 1;
            this.RedeZB.Text = "N/A";
            this.RedeZB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // EntradaRedeZB
            // 
            this.EntradaRedeZB.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.EntradaRedeZB.Location = new System.Drawing.Point(23, 30);
            this.EntradaRedeZB.Name = "EntradaRedeZB";
            this.EntradaRedeZB.Size = new System.Drawing.Size(104, 20);
            this.EntradaRedeZB.TabIndex = 0;
            this.EntradaRedeZB.Text = "ID";
            this.EntradaRedeZB.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBoxNodeIdentifier
            // 
            this.groupBoxNodeIdentifier.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxNodeIdentifier.AutoSize = true;
            this.groupBoxNodeIdentifier.Controls.Add(this.ConfigNodeIdentifier);
            this.groupBoxNodeIdentifier.Controls.Add(this.NodeIdentifierAtual);
            this.groupBoxNodeIdentifier.Controls.Add(this.EntradaNodeIdentifier);
            this.groupBoxNodeIdentifier.Location = new System.Drawing.Point(12, 255);
            this.groupBoxNodeIdentifier.Name = "groupBoxNodeIdentifier";
            this.groupBoxNodeIdentifier.Size = new System.Drawing.Size(404, 75);
            this.groupBoxNodeIdentifier.TabIndex = 3;
            this.groupBoxNodeIdentifier.TabStop = false;
            this.groupBoxNodeIdentifier.Text = "Setup Node Identifier";
            // 
            // ConfigNodeIdentifier
            // 
            this.ConfigNodeIdentifier.Location = new System.Drawing.Point(312, 27);
            this.ConfigNodeIdentifier.Name = "ConfigNodeIdentifier";
            this.ConfigNodeIdentifier.Size = new System.Drawing.Size(75, 23);
            this.ConfigNodeIdentifier.TabIndex = 2;
            this.ConfigNodeIdentifier.Text = "Configurar";
            this.ConfigNodeIdentifier.UseVisualStyleBackColor = true;
            // 
            // NodeIdentifierAtual
            // 
            this.NodeIdentifierAtual.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.NodeIdentifierAtual.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NodeIdentifierAtual.ForeColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.NodeIdentifierAtual.Location = new System.Drawing.Point(141, 27);
            this.NodeIdentifierAtual.Name = "NodeIdentifierAtual";
            this.NodeIdentifierAtual.Size = new System.Drawing.Size(151, 23);
            this.NodeIdentifierAtual.TabIndex = 1;
            this.NodeIdentifierAtual.Text = "N/A";
            this.NodeIdentifierAtual.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // EntradaNodeIdentifier
            // 
            this.EntradaNodeIdentifier.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.EntradaNodeIdentifier.Location = new System.Drawing.Point(23, 30);
            this.EntradaNodeIdentifier.Name = "EntradaNodeIdentifier";
            this.EntradaNodeIdentifier.Size = new System.Drawing.Size(104, 20);
            this.EntradaNodeIdentifier.TabIndex = 0;
            this.EntradaNodeIdentifier.Text = "Text";
            this.EntradaNodeIdentifier.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBoxDiagnostico
            // 
            this.groupBoxDiagnostico.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxDiagnostico.Controls.Add(this.progressOperacao);
            this.groupBoxDiagnostico.Controls.Add(this.labelStatusOperacao);
            this.groupBoxDiagnostico.Controls.Add(this.txtDiagnostico);
            this.groupBoxDiagnostico.Controls.Add(this.LabelModoComunicacao);
            this.groupBoxDiagnostico.Location = new System.Drawing.Point(12, 336);
            this.groupBoxDiagnostico.Name = "groupBoxDiagnostico";
            this.groupBoxDiagnostico.Size = new System.Drawing.Size(404, 177);
            this.groupBoxDiagnostico.TabIndex = 4;
            this.groupBoxDiagnostico.TabStop = false;
            this.groupBoxDiagnostico.Text = "Diagnostico";
            // 
            // progressOperacao
            // 
            this.progressOperacao.Location = new System.Drawing.Point(227, 19);
            this.progressOperacao.MarqueeAnimationSpeed = 25;
            this.progressOperacao.Name = "progressOperacao";
            this.progressOperacao.Size = new System.Drawing.Size(160, 18);
            this.progressOperacao.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressOperacao.TabIndex = 3;
            this.progressOperacao.Visible = false;
            // 
            // labelStatusOperacao
            // 
            this.labelStatusOperacao.AutoSize = true;
            this.labelStatusOperacao.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelStatusOperacao.Location = new System.Drawing.Point(141, 24);
            this.labelStatusOperacao.Name = "labelStatusOperacao";
            this.labelStatusOperacao.Size = new System.Drawing.Size(38, 13);
            this.labelStatusOperacao.TabIndex = 2;
            this.labelStatusOperacao.Text = "Pronto";
            this.labelStatusOperacao.Visible = false;
            // 
            // LabelModoComunicacao
            // 
            this.LabelModoComunicacao.AutoSize = true;
            this.LabelModoComunicacao.Location = new System.Drawing.Point(20, 24);
            this.LabelModoComunicacao.Name = "LabelModoComunicacao";
            this.LabelModoComunicacao.Size = new System.Drawing.Size(109, 13);
            this.LabelModoComunicacao.TabIndex = 0;
            this.LabelModoComunicacao.Text = "Modo: Desconhecido";
            // 
            // txtDiagnostico
            // 
            this.txtDiagnostico.Location = new System.Drawing.Point(23, 43);
            this.txtDiagnostico.Multiline = true;
            this.txtDiagnostico.Name = "txtDiagnostico";
            this.txtDiagnostico.ReadOnly = true;
            this.txtDiagnostico.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDiagnostico.Size = new System.Drawing.Size(364, 118);
            this.txtDiagnostico.TabIndex = 1;
            // 
            // FormConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(428, 525);
            this.Controls.Add(this.groupBoxDiagnostico);
            this.Controls.Add(this.groupBoxNodeIdentifier);
            this.Controls.Add(this.groupBoxRedeZB);
            this.Controls.Add(this.DataCall);
            this.Controls.Add(this.DataCallAtual);
            this.Name = "FormConfig";
            this.Text = "Configurações";
            this.DataCallAtual.ResumeLayout(false);
            this.DataCallAtual.PerformLayout();
            this.DataCall.ResumeLayout(false);
            this.groupBoxRedeZB.ResumeLayout(false);
            this.groupBoxRedeZB.PerformLayout();
            this.groupBoxNodeIdentifier.ResumeLayout(false);
            this.groupBoxNodeIdentifier.PerformLayout();
            this.groupBoxDiagnostico.ResumeLayout(false);
            this.groupBoxDiagnostico.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox DataCallAtual;
        private System.Windows.Forms.Label EndAlto;
        private System.Windows.Forms.Label APIMode;
        private System.Windows.Forms.Label EndBaixo;
        private System.Windows.Forms.GroupBox DataCall;
        private System.Windows.Forms.Button ConectarPortaCOM;
        private System.Windows.Forms.ComboBox comboBoxPortaCOM;
        private System.Windows.Forms.GroupBox groupBoxRedeZB;
        private System.Windows.Forms.TextBox EntradaRedeZB;
        private System.Windows.Forms.Label RedeZB;
        private System.Windows.Forms.Button ConfigRedeZB;
        private System.Windows.Forms.GroupBox groupBoxNodeIdentifier;
        private System.Windows.Forms.Button ConfigNodeIdentifier;
        private System.Windows.Forms.Label NodeIdentifierAtual;
        private System.Windows.Forms.TextBox EntradaNodeIdentifier;
        private System.Windows.Forms.GroupBox groupBoxDiagnostico;
        private System.Windows.Forms.ProgressBar progressOperacao;
        private System.Windows.Forms.Label labelStatusOperacao;
        private System.Windows.Forms.Label LabelModoComunicacao;
        private System.Windows.Forms.TextBox txtDiagnostico;
    }
}
