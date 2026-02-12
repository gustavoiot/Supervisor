using System.Windows.Forms;

namespace Supervisor
{
    partial class FormPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.BotaoMapa = new System.Windows.Forms.ToolStripButton();
            this.BotaoConfig = new System.Windows.Forms.ToolStripButton();
            this.webViewMapa = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.statusDataCallPictureBox = new System.Windows.Forms.PictureBox();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webViewMapa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.statusDataCallPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.BotaoMapa,
            this.BotaoConfig});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(974, 25);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // BotaoMapa
            // 
            this.BotaoMapa.CheckOnClick = true;
            this.BotaoMapa.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.BotaoMapa.Image = ((System.Drawing.Image)(resources.GetObject("BotaoMapa.Image")));
            this.BotaoMapa.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BotaoMapa.Name = "BotaoMapa";
            this.BotaoMapa.Size = new System.Drawing.Size(41, 22);
            this.BotaoMapa.Text = "Mapa";
            this.BotaoMapa.ToolTipText = "Mapa";
            this.BotaoMapa.Click += new System.EventHandler(this.BotaoMapa_Click);
            // 
            // BotaoConfig
            // 
            this.BotaoConfig.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.BotaoConfig.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BotaoConfig.Name = "BotaoConfig";
            this.BotaoConfig.Size = new System.Drawing.Size(88, 22);
            this.BotaoConfig.Text = "Configurações";
            this.BotaoConfig.Click += new System.EventHandler(this.BotaoConfig_Click);
            // 
            // webViewMapa
            // 
            this.webViewMapa.AllowExternalDrop = true;
            this.webViewMapa.CreationProperties = null;
            this.webViewMapa.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webViewMapa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webViewMapa.Location = new System.Drawing.Point(0, 25);
            this.webViewMapa.Name = "webViewMapa";
            this.webViewMapa.Size = new System.Drawing.Size(974, 567);
            this.webViewMapa.TabIndex = 1;
            this.webViewMapa.ZoomFactor = 1D;
            // 
            // statusDataCallPictureBox
            // 
            this.statusDataCallPictureBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.statusDataCallPictureBox.ErrorImage = null;
            this.statusDataCallPictureBox.Image = global::Supervisor.Properties.Resources.OfflineIcon;
            this.statusDataCallPictureBox.Location = new System.Drawing.Point(946, 4);
            this.statusDataCallPictureBox.Name = "statusDataCallPictureBox";
            this.statusDataCallPictureBox.Size = new System.Drawing.Size(16, 16);
            this.statusDataCallPictureBox.TabIndex = 2;
            this.statusDataCallPictureBox.TabStop = false;
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(974, 592);
            this.Controls.Add(this.statusDataCallPictureBox);
            this.Controls.Add(this.webViewMapa);
            this.Controls.Add(this.toolStrip1);
            this.Name = "FormPrincipal";
            this.Text = "Supervisor";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webViewMapa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.statusDataCallPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton BotaoMapa;
        private Microsoft.Web.WebView2.WinForms.WebView2 webViewMapa;
        private ToolStripButton BotaoConfig;
        private PictureBox statusDataCallPictureBox;
    }
}

