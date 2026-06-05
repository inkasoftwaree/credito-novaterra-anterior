namespace Logistica.Credito.Proyecto
{
    partial class FrmProyectoGetById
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            NoProyecto = new TextBox();
            NoDireccion = new TextBox();
            NuPartida = new TextBox();
            BtnGraba = new Button();
            BtnSale = new Button();
            GrdEtapa = new Mozo.Control.MzGrid();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(15, 7);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(65, 18);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(15, 42);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(70, 18);
            label2.TabIndex = 1;
            label2.Text = "Dirección:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(15, 106);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(57, 18);
            label3.TabIndex = 2;
            label3.Text = "Partida:";
            // 
            // NoProyecto
            // 
            NoProyecto.Location = new Point(120, 7);
            NoProyecto.Margin = new Padding(4);
            NoProyecto.Name = "NoProyecto";
            NoProyecto.Size = new Size(313, 26);
            NoProyecto.TabIndex = 0;
            NoProyecto.Tag = "";
            // 
            // NoDireccion
            // 
            NoDireccion.Location = new Point(120, 42);
            NoDireccion.Margin = new Padding(4);
            NoDireccion.Multiline = true;
            NoDireccion.Name = "NoDireccion";
            NoDireccion.Size = new Size(313, 56);
            NoDireccion.TabIndex = 1;
            // 
            // NuPartida
            // 
            NuPartida.Location = new Point(120, 106);
            NuPartida.Margin = new Padding(4);
            NuPartida.Name = "NuPartida";
            NuPartida.Size = new Size(313, 26);
            NuPartida.TabIndex = 2;
            // 
            // BtnGraba
            // 
            BtnGraba.Location = new Point(8, 26);
            BtnGraba.Margin = new Padding(4);
            BtnGraba.Name = "BtnGraba";
            BtnGraba.Size = new Size(100, 30);
            BtnGraba.TabIndex = 6;
            BtnGraba.Text = "Grabar";
            BtnGraba.UseVisualStyleBackColor = true;
            BtnGraba.Click += BtnGraba_Click;
            // 
            // BtnSale
            // 
            BtnSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnSale.Location = new Point(7, 504);
            BtnSale.Margin = new Padding(4);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(100, 30);
            BtnSale.TabIndex = 7;
            BtnSale.Text = "Salir";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // GrdEtapa
            // 
            GrdEtapa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdEtapa.AutoSize = true;
            GrdEtapa.Location = new Point(1, 137);
            GrdEtapa.Margin = new Padding(3, 1, 3, 1);
            GrdEtapa.Name = "GrdEtapa";
            GrdEtapa.Size = new Size(878, 402);
            GrdEtapa.TabIndex = 9;          
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnGraba);
            groupBox1.Controls.Add(BtnSale);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(887, 0);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(115, 539);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // FrmProyectoGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = BtnSale;
            ClientSize = new Size(1002, 539);
            Controls.Add(groupBox1);
            Controls.Add(GrdEtapa);
            Controls.Add(NuPartida);
            Controls.Add(NoDireccion);
            Controls.Add(NoProyecto);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmProyectoGetById";
            Text = "Proyecto";
            Load += FrmProyectoGetById_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox NoProyecto;
        private TextBox NoDireccion;
        private TextBox NuPartida;
        private Button BtnGraba;
        private Button BtnSale;
        private Mozo.Control.MzGrid GrdEtapa;
        private GroupBox groupBox1;
    }
}