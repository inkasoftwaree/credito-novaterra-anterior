namespace Logistica.Inventario.Articulo
{
    partial class FrmArticuloGetById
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
            TabArticulo = new TabControl();
            TabArticuloPrincipal = new TabPage();
            GrdArticuloStock = new Mozo.Control.MzGrid();
            groupBox1 = new GroupBox();
            CoUnidadEntrada = new ComboBox();
            label10 = new Label();
            QtUnidadEntrada = new TextBox();
            CoUnidadSalida = new ComboBox();
            label9 = new Label();
            QtUnidadSalida = new TextBox();
            CoMarca = new Marca.Control.MzMarca();
            label14 = new Label();
            CoTributario = new TextBox();
            groupBox4 = new GroupBox();
            BtnArticuloGraba = new Button();
            groupBox3 = new GroupBox();
            label18 = new Label();
            GrdTipoPrecio = new Mozo.Control.MzGrid();
            LblMonedaSsPrecioVenta = new Label();
            SsPrecioVentaMinimo = new TextBox();
            PqMargenMinimo = new TextBox();
            groupBox2 = new GroupBox();
            LblMonedaSsPrecioCompra = new Label();
            LblMonedaTipoCambio = new Label();
            label12 = new Label();
            CoMoneda = new ComboBox();
            label13 = new Label();
            SsPrecioCompra = new TextBox();
            label11 = new Label();
            label8 = new Label();
            CoImpuesto = new ComboBox();
            label7 = new Label();
            CoInterno = new TextBox();
            NoModelo = new TextBox();
            NoArticulo = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            CoArticuloNorma = new ComboBox();
            CoClase = new ComboBox();
            CoFamilia = new ComboBox();
            CoSegmento = new ComboBox();
            CoSegmentoGrupo = new ComboBox();
            BtnArticuloSale = new Button();
            TabArticulo.SuspendLayout();
            TabArticuloPrincipal.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // TabArticulo
            // 
            TabArticulo.Controls.Add(TabArticuloPrincipal);
            TabArticulo.Location = new Point(0, 0);
            TabArticulo.Name = "TabArticulo";
            TabArticulo.SelectedIndex = 0;
            TabArticulo.Size = new Size(871, 660);
            TabArticulo.TabIndex = 23;
            // 
            // TabArticuloPrincipal
            // 
            TabArticuloPrincipal.Controls.Add(GrdArticuloStock);
            TabArticuloPrincipal.Controls.Add(groupBox1);
            TabArticuloPrincipal.Controls.Add(CoMarca);
            TabArticuloPrincipal.Controls.Add(label14);
            TabArticuloPrincipal.Controls.Add(CoTributario);
            TabArticuloPrincipal.Controls.Add(groupBox4);
            TabArticuloPrincipal.Controls.Add(groupBox3);
            TabArticuloPrincipal.Controls.Add(groupBox2);
            TabArticuloPrincipal.Controls.Add(label11);
            TabArticuloPrincipal.Controls.Add(label8);
            TabArticuloPrincipal.Controls.Add(CoImpuesto);
            TabArticuloPrincipal.Controls.Add(label7);
            TabArticuloPrincipal.Controls.Add(CoInterno);
            TabArticuloPrincipal.Controls.Add(NoModelo);
            TabArticuloPrincipal.Controls.Add(NoArticulo);
            TabArticuloPrincipal.Controls.Add(label4);
            TabArticuloPrincipal.Controls.Add(label5);
            TabArticuloPrincipal.Controls.Add(label6);
            TabArticuloPrincipal.Controls.Add(label3);
            TabArticuloPrincipal.Controls.Add(label2);
            TabArticuloPrincipal.Controls.Add(label1);
            TabArticuloPrincipal.Controls.Add(CoArticuloNorma);
            TabArticuloPrincipal.Controls.Add(CoClase);
            TabArticuloPrincipal.Controls.Add(CoFamilia);
            TabArticuloPrincipal.Controls.Add(CoSegmento);
            TabArticuloPrincipal.Controls.Add(CoSegmentoGrupo);
            TabArticuloPrincipal.Location = new Point(4, 27);
            TabArticuloPrincipal.Name = "TabArticuloPrincipal";
            TabArticuloPrincipal.Padding = new Padding(3);
            TabArticuloPrincipal.Size = new Size(863, 629);
            TabArticuloPrincipal.TabIndex = 0;
            TabArticuloPrincipal.Text = "Principales";
            TabArticuloPrincipal.UseVisualStyleBackColor = true;
            // 
            // GrdArticuloStock
            // 
            GrdArticuloStock.Location = new Point(0, 440);
            GrdArticuloStock.Margin = new Padding(0);
            GrdArticuloStock.Name = "GrdArticuloStock";
            GrdArticuloStock.Size = new Size(740, 174);
            GrdArticuloStock.TabIndex = 56;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(CoUnidadEntrada);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(QtUnidadEntrada);
            groupBox1.Controls.Add(CoUnidadSalida);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(QtUnidadSalida);
            groupBox1.Location = new Point(0, 292);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(192, 133);
            groupBox1.TabIndex = 55;
            groupBox1.TabStop = false;
            groupBox1.Text = "Unidad";
            // 
            // CoUnidadEntrada
            // 
            CoUnidadEntrada.DropDownStyle = ComboBoxStyle.DropDownList;
            CoUnidadEntrada.FormattingEnabled = true;
            CoUnidadEntrada.Location = new Point(55, 49);
            CoUnidadEntrada.Name = "CoUnidadEntrada";
            CoUnidadEntrada.Size = new Size(130, 26);
            CoUnidadEntrada.TabIndex = 24;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label10.Location = new Point(6, 78);
            label10.Name = "label10";
            label10.Size = new Size(49, 18);
            label10.TabIndex = 54;
            label10.Text = "Salida:";
            // 
            // QtUnidadEntrada
            // 
            QtUnidadEntrada.Location = new Point(5, 49);
            QtUnidadEntrada.Name = "QtUnidadEntrada";
            QtUnidadEntrada.Size = new Size(50, 26);
            QtUnidadEntrada.TabIndex = 23;
            QtUnidadEntrada.TextAlign = HorizontalAlignment.Right;
            // 
            // CoUnidadSalida
            // 
            CoUnidadSalida.DropDownStyle = ComboBoxStyle.DropDownList;
            CoUnidadSalida.FormattingEnabled = true;
            CoUnidadSalida.Location = new Point(55, 99);
            CoUnidadSalida.Name = "CoUnidadSalida";
            CoUnidadSalida.Size = new Size(130, 26);
            CoUnidadSalida.TabIndex = 53;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(5, 28);
            label9.Name = "label9";
            label9.Size = new Size(63, 18);
            label9.TabIndex = 25;
            label9.Text = "Entrada:";
            // 
            // QtUnidadSalida
            // 
            QtUnidadSalida.Location = new Point(5, 99);
            QtUnidadSalida.Name = "QtUnidadSalida";
            QtUnidadSalida.Size = new Size(50, 26);
            QtUnidadSalida.TabIndex = 52;
            QtUnidadSalida.TextAlign = HorizontalAlignment.Right;
            // 
            // CoMarca
            // 
            CoMarca.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            CoMarca.Location = new Point(140, 210);
            CoMarca.Margin = new Padding(4);
            CoMarca.Name = "CoMarca";
            CoMarca.SelectedValue = null;
            CoMarca.Size = new Size(236, 26);
            CoMarca.TabIndex = 48;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label14.Location = new Point(301, 251);
            label14.Name = "label14";
            label14.Size = new Size(59, 18);
            label14.TabIndex = 47;
            label14.Text = "Tributo:";
            // 
            // CoTributario
            // 
            CoTributario.Location = new Point(370, 250);
            CoTributario.Name = "CoTributario";
            CoTributario.Size = new Size(150, 26);
            CoTributario.TabIndex = 46;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnArticuloGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Location = new Point(745, 3);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(115, 623);
            groupBox4.TabIndex = 45;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnArticuloGraba
            // 
            BtnArticuloGraba.Location = new Point(10, 20);
            BtnArticuloGraba.Name = "BtnArticuloGraba";
            BtnArticuloGraba.Size = new Size(100, 30);
            BtnArticuloGraba.TabIndex = 25;
            BtnArticuloGraba.Text = "Grabar";
            BtnArticuloGraba.UseVisualStyleBackColor = true;
            BtnArticuloGraba.Click += BtnArticuloGraba_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(LblMonedaSsPrecioVenta);
            groupBox3.Controls.Add(label18);
            groupBox3.Controls.Add(GrdTipoPrecio);
            groupBox3.Controls.Add(SsPrecioVentaMinimo);
            groupBox3.Controls.Add(PqMargenMinimo);
            groupBox3.Location = new Point(335, 292);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(405, 148);
            groupBox3.TabIndex = 43;
            groupBox3.TabStop = false;
            groupBox3.Text = "Precio venta:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label18.Location = new Point(6, 30);
            label18.Name = "label18";
            label18.Size = new Size(78, 18);
            label18.TabIndex = 51;
            label18.Text = "% Minimo:";
            // 
            // GrdTipoPrecio
            // 
            GrdTipoPrecio.Location = new Point(5, 60);
            GrdTipoPrecio.Margin = new Padding(0);
            GrdTipoPrecio.Name = "GrdTipoPrecio";
            GrdTipoPrecio.Size = new Size(395, 82);
            GrdTipoPrecio.TabIndex = 50;
            // 
            // LblMonedaSsPrecioVenta
            // 
            LblMonedaSsPrecioVenta.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblMonedaSsPrecioVenta.Location = new Point(160, 10);
            LblMonedaSsPrecioVenta.Name = "LblMonedaSsPrecioVenta";
            LblMonedaSsPrecioVenta.Size = new Size(120, 17);
            LblMonedaSsPrecioVenta.TabIndex = 22;
            LblMonedaSsPrecioVenta.Text = "..";
            LblMonedaSsPrecioVenta.TextAlign = ContentAlignment.TopRight;
            // 
            // SsPrecioVentaMinimo
            // 
            SsPrecioVentaMinimo.Location = new Point(156, 27);
            SsPrecioVentaMinimo.Name = "SsPrecioVentaMinimo";
            SsPrecioVentaMinimo.ReadOnly = true;
            SsPrecioVentaMinimo.Size = new Size(130, 26);
            SsPrecioVentaMinimo.TabIndex = 23;
            SsPrecioVentaMinimo.TextAlign = HorizontalAlignment.Right;
            // 
            // PqMargenMinimo
            // 
            PqMargenMinimo.Location = new Point(90, 27);
            PqMargenMinimo.Name = "PqMargenMinimo";
            PqMargenMinimo.Size = new Size(60, 26);
            PqMargenMinimo.TabIndex = 15;
            PqMargenMinimo.TextAlign = HorizontalAlignment.Right;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(LblMonedaSsPrecioCompra);
            groupBox2.Controls.Add(LblMonedaTipoCambio);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(CoMoneda);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(SsPrecioCompra);
            groupBox2.Location = new Point(200, 292);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(130, 133);
            groupBox2.TabIndex = 42;
            groupBox2.TabStop = false;
            groupBox2.Text = "Compra:";
            // 
            // LblMonedaSsPrecioCompra
            // 
            LblMonedaSsPrecioCompra.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblMonedaSsPrecioCompra.Location = new Point(55, 29);
            LblMonedaSsPrecioCompra.Name = "LblMonedaSsPrecioCompra";
            LblMonedaSsPrecioCompra.Size = new Size(69, 17);
            LblMonedaSsPrecioCompra.TabIndex = 21;
            LblMonedaSsPrecioCompra.Text = "..";
            LblMonedaSsPrecioCompra.TextAlign = ContentAlignment.TopRight;
            // 
            // LblMonedaTipoCambio
            // 
            LblMonedaTipoCambio.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblMonedaTipoCambio.Location = new Point(72, 81);
            LblMonedaTipoCambio.Name = "LblMonedaTipoCambio";
            LblMonedaTipoCambio.Size = new Size(55, 17);
            LblMonedaTipoCambio.TabIndex = 22;
            LblMonedaTipoCambio.Text = "..";
            LblMonedaTipoCambio.TextAlign = ContentAlignment.TopRight;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label12.Location = new Point(5, 78);
            label12.Name = "label12";
            label12.Size = new Size(65, 18);
            label12.TabIndex = 20;
            label12.Text = "Moneda:";
            // 
            // CoMoneda
            // 
            CoMoneda.DropDownStyle = ComboBoxStyle.DropDownList;
            CoMoneda.FormattingEnabled = true;
            CoMoneda.Location = new Point(5, 99);
            CoMoneda.Name = "CoMoneda";
            CoMoneda.Size = new Size(120, 26);
            CoMoneda.TabIndex = 19;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label13.Location = new Point(5, 27);
            label13.Name = "label13";
            label13.Size = new Size(54, 18);
            label13.TabIndex = 17;
            label13.Text = "Monto:";
            // 
            // SsPrecioCompra
            // 
            SsPrecioCompra.Location = new Point(5, 48);
            SsPrecioCompra.Name = "SsPrecioCompra";
            SsPrecioCompra.Size = new Size(120, 26);
            SsPrecioCompra.TabIndex = 15;
            SsPrecioCompra.TextAlign = HorizontalAlignment.Right;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label11.Location = new Point(540, 250);
            label11.Name = "label11";
            label11.Size = new Size(76, 18);
            label11.TabIndex = 41;
            label11.Text = "Impuesto:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(10, 250);
            label8.Name = "label8";
            label8.Size = new Size(56, 18);
            label8.TabIndex = 38;
            label8.Text = "Codigo:";
            // 
            // CoImpuesto
            // 
            CoImpuesto.DropDownStyle = ComboBoxStyle.DropDownList;
            CoImpuesto.FormattingEnabled = true;
            CoImpuesto.Location = new Point(620, 250);
            CoImpuesto.Name = "CoImpuesto";
            CoImpuesto.Size = new Size(120, 26);
            CoImpuesto.TabIndex = 40;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(383, 213);
            label7.Name = "label7";
            label7.Size = new Size(59, 18);
            label7.TabIndex = 37;
            label7.Text = "Modelo:";
            // 
            // CoInterno
            // 
            CoInterno.Location = new Point(140, 250);
            CoInterno.Name = "CoInterno";
            CoInterno.Size = new Size(150, 26);
            CoInterno.TabIndex = 36;
            // 
            // NoModelo
            // 
            NoModelo.Location = new Point(460, 210);
            NoModelo.Name = "NoModelo";
            NoModelo.Size = new Size(280, 26);
            NoModelo.TabIndex = 35;
            // 
            // NoArticulo
            // 
            NoArticulo.Location = new Point(540, 170);
            NoArticulo.Name = "NoArticulo";
            NoArticulo.Size = new Size(200, 26);
            NoArticulo.TabIndex = 34;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(10, 210);
            label4.Name = "label4";
            label4.Size = new Size(53, 18);
            label4.TabIndex = 33;
            label4.Text = "Marca:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(10, 170);
            label5.Name = "label5";
            label5.Size = new Size(127, 18);
            label5.TabIndex = 32;
            label5.Text = "Nombre Producto:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(10, 130);
            label6.Name = "label6";
            label6.Size = new Size(47, 18);
            label6.TabIndex = 31;
            label6.Text = "Clase:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(10, 90);
            label3.Name = "label3";
            label3.Size = new Size(56, 18);
            label3.TabIndex = 30;
            label3.Text = "Familia:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(10, 50);
            label2.Name = "label2";
            label2.Size = new Size(79, 18);
            label2.TabIndex = 29;
            label2.Text = "Segmento:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(123, 18);
            label1.TabIndex = 28;
            label1.Text = "Grupo Segmento:";
            // 
            // CoArticuloNorma
            // 
            CoArticuloNorma.DropDownStyle = ComboBoxStyle.DropDownList;
            CoArticuloNorma.FormattingEnabled = true;
            CoArticuloNorma.Location = new Point(140, 170);
            CoArticuloNorma.Name = "CoArticuloNorma";
            CoArticuloNorma.Size = new Size(400, 26);
            CoArticuloNorma.TabIndex = 27;
            // 
            // CoClase
            // 
            CoClase.DropDownStyle = ComboBoxStyle.DropDownList;
            CoClase.FormattingEnabled = true;
            CoClase.Location = new Point(140, 130);
            CoClase.Name = "CoClase";
            CoClase.Size = new Size(600, 26);
            CoClase.TabIndex = 26;
            // 
            // CoFamilia
            // 
            CoFamilia.DropDownStyle = ComboBoxStyle.DropDownList;
            CoFamilia.FormattingEnabled = true;
            CoFamilia.Location = new Point(140, 90);
            CoFamilia.Name = "CoFamilia";
            CoFamilia.Size = new Size(600, 26);
            CoFamilia.TabIndex = 25;
            // 
            // CoSegmento
            // 
            CoSegmento.DropDownStyle = ComboBoxStyle.DropDownList;
            CoSegmento.FormattingEnabled = true;
            CoSegmento.Location = new Point(140, 50);
            CoSegmento.Name = "CoSegmento";
            CoSegmento.Size = new Size(600, 26);
            CoSegmento.TabIndex = 24;
            // 
            // CoSegmentoGrupo
            // 
            CoSegmentoGrupo.DropDownStyle = ComboBoxStyle.DropDownList;
            CoSegmentoGrupo.FormattingEnabled = true;
            CoSegmentoGrupo.Location = new Point(140, 10);
            CoSegmentoGrupo.Name = "CoSegmentoGrupo";
            CoSegmentoGrupo.Size = new Size(600, 26);
            CoSegmentoGrupo.TabIndex = 23;
            // 
            // BtnArticuloSale
            // 
            BtnArticuloSale.Location = new Point(759, 659);
            BtnArticuloSale.Name = "BtnArticuloSale";
            BtnArticuloSale.Size = new Size(100, 30);
            BtnArticuloSale.TabIndex = 24;
            BtnArticuloSale.Text = "Salir";
            BtnArticuloSale.UseVisualStyleBackColor = true;
            BtnArticuloSale.Click += BtnArticuloSale_Click;
            // 
            // FrmArticuloGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(869, 690);
            Controls.Add(BtnArticuloSale);
            Controls.Add(TabArticulo);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmArticuloGetById";
            Text = "Producto";
            Load += FrmArticuloGetById_Load;
            TabArticulo.ResumeLayout(false);
            TabArticuloPrincipal.ResumeLayout(false);
            TabArticuloPrincipal.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label label16;
        private ComboBox comboBox1;
        private TabControl TabArticulo;
        private TabPage TabArticuloPrincipal;
        private GroupBox groupBox3;
        private TextBox SsPrecioVentaMinimo;
        private Label LblMonedaSsPrecioVenta;
        private TextBox PqMargenMinimo;
        private GroupBox groupBox2;
        private Label LblMonedaTipoCambio;
        private Label LblMonedaSsPrecioCompra;
        private Label label12;
        private ComboBox CoMoneda;
        private Label label13;
        private TextBox SsPrecioCompra;
        private Label label11;
        private GroupBox groupBox1;
        private Label label10;
        private ComboBox CoUnidadSalida;
        private TextBox QtUnidadSalida;
        private Label label9;
        private ComboBox CoUnidadEntrada;
        private TextBox QtUnidadEntrada;
        private Label label8;
        private ComboBox CoImpuesto;
        private Label label7;
        private TextBox CoInterno;
        private TextBox NoModelo;
        private TextBox NoArticulo;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox CoArticuloNorma;
        private ComboBox CoClase;
        private ComboBox CoFamilia;
        private ComboBox CoSegmento;
        private ComboBox CoSegmentoGrupo;
        private Button BtnArticuloSale;
        private GroupBox groupBox4;
        private Button BtnArticuloGraba;
        private Label label14;
        private TextBox CoTributario;
        private Mozo.Control.MzGrid GrdTipoPrecio;
        private Marca.Control.MzMarca CoMarca;
        private Label label18;
        private Mozo.Control.MzGrid GrdArticuloStock;
    }
}