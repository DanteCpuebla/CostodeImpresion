namespace PreciodeImpresion
{
    partial class Inicio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inicio));
            cbImpresoras = new ComboBox();
            btnBlack = new Button();
            btnColor = new Button();
            lblPrecio = new Label();
            label1 = new Label();
            panelDrop = new Panel();
            label2 = new Label();
            listBoxArchivos = new ListBox();
            btnLimpiar = new Button();
            btnImprimir = new Button();
            notifyIcon1 = new NotifyIcon(components);
            contextMenuStrip1 = new ContextMenuStrip(components);
            salirToolStripMenuItem = new ToolStripMenuItem();
            panelDrop.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // cbImpresoras
            // 
            cbImpresoras.FormattingEnabled = true;
            cbImpresoras.Location = new Point(147, 12);
            cbImpresoras.Name = "cbImpresoras";
            cbImpresoras.Size = new Size(184, 23);
            cbImpresoras.TabIndex = 1;
            cbImpresoras.Text = "SELECCIONE UNA IMPRESORA";
            cbImpresoras.SelectedIndexChanged += cbImpresoras_SelectedIndexChanged;
            // 
            // btnBlack
            // 
            btnBlack.Location = new Point(12, 61);
            btnBlack.Name = "btnBlack";
            btnBlack.Size = new Size(129, 43);
            btnBlack.TabIndex = 2;
            btnBlack.Text = "B/N";
            btnBlack.UseVisualStyleBackColor = true;
            btnBlack.Click += btnBlack_Click;
            // 
            // btnColor
            // 
            btnColor.Location = new Point(12, 12);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(129, 43);
            btnColor.TabIndex = 2;
            btnColor.Text = "COLOR";
            btnColor.UseVisualStyleBackColor = true;
            btnColor.Click += btnColor_Click;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI", 14F);
            lblPrecio.ForeColor = SystemColors.ButtonFace;
            lblPrecio.Location = new Point(437, 394);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(20, 25);
            lblPrecio.TabIndex = 3;
            lblPrecio.Text = "-";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(339, 394);
            label1.Name = "label1";
            label1.Size = new Size(65, 25);
            label1.TabIndex = 3;
            label1.Text = "Precio";
            // 
            // panelDrop
            // 
            panelDrop.AllowDrop = true;
            panelDrop.BackColor = Color.FromArgb(80, 80, 80);
            panelDrop.Controls.Add(label2);
            panelDrop.ForeColor = Color.Black;
            panelDrop.ImeMode = ImeMode.On;
            panelDrop.Location = new Point(12, 122);
            panelDrop.Name = "panelDrop";
            panelDrop.Size = new Size(303, 247);
            panelDrop.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(12, 114);
            label2.Name = "label2";
            label2.Size = new Size(279, 25);
            label2.TabIndex = 0;
            label2.Text = "ARRASTRE LOS ARCHIVOS AQUí";
            // 
            // listBoxArchivos
            // 
            listBoxArchivos.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBoxArchivos.FormattingEnabled = true;
            listBoxArchivos.HorizontalScrollbar = true;
            listBoxArchivos.ItemHeight = 19;
            listBoxArchivos.Location = new Point(339, 12);
            listBoxArchivos.Name = "listBoxArchivos";
            listBoxArchivos.ScrollAlwaysVisible = true;
            listBoxArchivos.Size = new Size(448, 365);
            listBoxArchivos.TabIndex = 5;
            listBoxArchivos.SelectedIndexChanged += listBoxArchivos_SelectedIndexChanged;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(147, 67);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(88, 31);
            btnLimpiar.TabIndex = 6;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnImprimir
            // 
            btnImprimir.Location = new Point(241, 67);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(88, 31);
            btnImprimir.TabIndex = 6;
            btnImprimir.Text = "Imprimir";
            btnImprimir.UseVisualStyleBackColor = true;
            btnImprimir.Click += btnImprimir_Click;
            // 
            // notifyIcon1
            // 
            notifyIcon1.ContextMenuStrip = contextMenuStrip1;
            notifyIcon1.Icon = (Icon)resources.GetObject("notifyIcon1.Icon");
            notifyIcon1.Text = "CALCULAR COSTO";
            notifyIcon1.Visible = true;
            notifyIcon1.MouseDoubleClick += notifyIcon1_MouseDoubleClick;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { salirToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(97, 26);
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(96, 22);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // Inicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(50, 50, 50);
            ClientSize = new Size(799, 470);
            Controls.Add(btnImprimir);
            Controls.Add(btnLimpiar);
            Controls.Add(listBoxArchivos);
            Controls.Add(panelDrop);
            Controls.Add(label1);
            Controls.Add(lblPrecio);
            Controls.Add(btnColor);
            Controls.Add(btnBlack);
            Controls.Add(cbImpresoras);
            Icon = (Icon)resources.GetObject("$this.Icon");
            ImeMode = ImeMode.On;
            Name = "Inicio";
            Text = "CALCULAR COSTO DE IMPRESION ";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            panelDrop.ResumeLayout(false);
            panelDrop.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cbImpresoras;
        private Button btnBlack;
        private Button btnColor;
        private Label lblPrecio;
        private Label label1;
        private Panel panelDrop;
        private Label label2;
        private ListBox listBoxArchivos;
        private Button btnLimpiar;
        private Button btnImprimir;
        private NotifyIcon notifyIcon1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem salirToolStripMenuItem;
    }
}
