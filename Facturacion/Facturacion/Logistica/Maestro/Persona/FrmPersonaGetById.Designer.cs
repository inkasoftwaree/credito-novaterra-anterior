namespace Logistica.Maestro.Persona
{
    partial class FrmPersonaGetById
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
            components = new System.ComponentModel.Container();
            TabPersonaContacto = new TabPage();
            groupBox6 = new GroupBox();
            BtnTelCorSale = new Button();
            GrdCorreoElectronico = new Mozo.Control.MzGrid();
            GrdTelefonoFijo = new Mozo.Control.MzGrid();
            GrdTelefonoMovil = new Mozo.Control.MzGrid();
            TabPersonaDatoPrinccipal = new TabPage();
            groupBox1 = new GroupBox();
            label12 = new Label();
            NoTipoDescendiente = new Label();
            NoApellidoM = new TextBox();
            LblTipoPersona = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            CoTipoDocumento = new ComboBox();
            NuDocumento = new TextBox();
            NoPersona = new TextBox();
            NoApellidoP = new TextBox();
            FeNacimiento = new DateTimePicker();
            label5 = new Label();
            CoEstadoCivil = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            CoSexo = new ComboBox();
            groupBox4 = new GroupBox();
            BtnPersonaGraba = new Button();
            BtnSale = new Button();
            groupBox2 = new GroupBox();
            label8 = new Label();
            NoReferencia = new TextBox();
            CoDepartamento = new ComboBox();
            label11 = new Label();
            label9 = new Label();
            NoDireccion = new TextBox();
            CoProvincia = new ComboBox();
            label10 = new Label();
            CoDistrito = new ComboBox();
            GrpContacto = new GroupBox();
            NoCorreoElectronico = new TextBox();
            LblNoCorreoElectronico = new Label();
            NoTelefonoFijo = new TextBox();
            LblNoTelefonoFijo = new Label();
            NoTelefonoMovil = new TextBox();
            LblNoTelefonoMovil = new Label();
            TabPersona = new TabControl();
            MnuPersonaTrabajo = new TabPage();
            groupBox7 = new GroupBox();
            BtnPersonaTrabajoGraba = new Button();
            BtnPersonaTrabajoSale = new Button();
            SsIngresoMensual = new TextBox();
            label13 = new Label();
            TabPersonaContrato = new TabPage();
            GrdContrato = new Mozo.Control.MzGrid();
            TabPersonaDescendiente = new TabPage();
            groupBox5 = new GroupBox();
            BtnPersonaDescendienteSale = new Button();
            GrdPersonaDescendiente = new Mozo.Control.MzGrid();
            TabPersonaRol = new TabPage();
            GrdRol = new Mozo.Control.MzGrid();
            groupBox3 = new GroupBox();
            BtnTipoPersonaGraba = new Button();
            BtnTipoPersonaSale = new Button();
            MnuPersonaDescendiente = new ContextMenuStrip(components);
            TabPersonaContacto.SuspendLayout();
            groupBox6.SuspendLayout();
            TabPersonaDatoPrinccipal.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox2.SuspendLayout();
            GrpContacto.SuspendLayout();
            TabPersona.SuspendLayout();
            MnuPersonaTrabajo.SuspendLayout();
            groupBox7.SuspendLayout();
            TabPersonaContrato.SuspendLayout();
            TabPersonaDescendiente.SuspendLayout();
            groupBox5.SuspendLayout();
            TabPersonaRol.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // TabPersonaContacto
            // 
            TabPersonaContacto.Controls.Add(groupBox6);
            TabPersonaContacto.Controls.Add(GrdCorreoElectronico);
            TabPersonaContacto.Controls.Add(GrdTelefonoFijo);
            TabPersonaContacto.Controls.Add(GrdTelefonoMovil);
            TabPersonaContacto.Location = new Point(4, 24);
            TabPersonaContacto.Name = "TabPersonaContacto";
            TabPersonaContacto.Padding = new Padding(3);
            TabPersonaContacto.Size = new Size(619, 543);
            TabPersonaContacto.TabIndex = 1;
            TabPersonaContacto.Text = "Contacto";
            TabPersonaContacto.UseVisualStyleBackColor = true;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(BtnTelCorSale);
            groupBox6.Dock = DockStyle.Right;
            groupBox6.Location = new Point(501, 3);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(115, 537);
            groupBox6.TabIndex = 35;
            groupBox6.TabStop = false;
            groupBox6.Text = "Opciones";
            // 
            // BtnTelCorSale
            // 
            BtnTelCorSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnTelCorSale.Location = new Point(9, 501);
            BtnTelCorSale.Name = "BtnTelCorSale";
            BtnTelCorSale.Size = new Size(100, 30);
            BtnTelCorSale.TabIndex = 6;
            BtnTelCorSale.Text = "Salir";
            BtnTelCorSale.UseVisualStyleBackColor = true;
            BtnTelCorSale.Click += BtnTelCorSale_Click;
            // 
            // GrdCorreoElectronico
            // 
            GrdCorreoElectronico.Location = new Point(0, 340);
            GrdCorreoElectronico.Margin = new Padding(3, 1, 3, 1);
            GrdCorreoElectronico.Name = "GrdCorreoElectronico";
            GrdCorreoElectronico.Size = new Size(490, 170);
            GrdCorreoElectronico.TabIndex = 34;
            // 
            // GrdTelefonoFijo
            // 
            GrdTelefonoFijo.Location = new Point(0, 170);
            GrdTelefonoFijo.Margin = new Padding(3, 1, 3, 1);
            GrdTelefonoFijo.Name = "GrdTelefonoFijo";
            GrdTelefonoFijo.Size = new Size(490, 170);
            GrdTelefonoFijo.TabIndex = 33;
            // 
            // GrdTelefonoMovil
            // 
            GrdTelefonoMovil.Location = new Point(0, 0);
            GrdTelefonoMovil.Margin = new Padding(3, 1, 3, 1);
            GrdTelefonoMovil.Name = "GrdTelefonoMovil";
            GrdTelefonoMovil.Size = new Size(490, 170);
            GrdTelefonoMovil.TabIndex = 32;
            // 
            // TabPersonaDatoPrinccipal
            // 
            TabPersonaDatoPrinccipal.Controls.Add(groupBox1);
            TabPersonaDatoPrinccipal.Controls.Add(groupBox4);
            TabPersonaDatoPrinccipal.Controls.Add(groupBox2);
            TabPersonaDatoPrinccipal.Controls.Add(GrpContacto);
            TabPersonaDatoPrinccipal.Location = new Point(4, 27);
            TabPersonaDatoPrinccipal.Name = "TabPersonaDatoPrinccipal";
            TabPersonaDatoPrinccipal.Padding = new Padding(3);
            TabPersonaDatoPrinccipal.Size = new Size(619, 540);
            TabPersonaDatoPrinccipal.TabIndex = 0;
            TabPersonaDatoPrinccipal.Text = "Datos Principales";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(NoTipoDescendiente);
            groupBox1.Controls.Add(NoApellidoM);
            groupBox1.Controls.Add(LblTipoPersona);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(CoTipoDocumento);
            groupBox1.Controls.Add(NuDocumento);
            groupBox1.Controls.Add(NoPersona);
            groupBox1.Controls.Add(NoApellidoP);
            groupBox1.Controls.Add(FeNacimiento);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(CoEstadoCivil);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(CoSexo);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(490, 230);
            groupBox1.TabIndex = 25;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos principales:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label12.Location = new Point(250, 193);
            label12.Name = "label12";
            label12.Size = new Size(65, 18);
            label12.TabIndex = 17;
            label12.Text = "Relación:";
            // 
            // NoTipoDescendiente
            // 
            NoTipoDescendiente.BorderStyle = BorderStyle.Fixed3D;
            NoTipoDescendiente.ForeColor = Color.FromArgb(64, 64, 64);
            NoTipoDescendiente.Location = new Point(350, 190);
            NoTipoDescendiente.Name = "NoTipoDescendiente";
            NoTipoDescendiente.Size = new Size(129, 26);
            NoTipoDescendiente.TabIndex = 16;
            NoTipoDescendiente.Text = "TipoPersona";
            NoTipoDescendiente.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // NoApellidoM
            // 
            NoApellidoM.Location = new Point(350, 110);
            NoApellidoM.MaxLength = 40;
            NoApellidoM.Name = "NoApellidoM";
            NoApellidoM.Size = new Size(130, 26);
            NoApellidoM.TabIndex = 8;
            // 
            // LblTipoPersona
            // 
            LblTipoPersona.BorderStyle = BorderStyle.Fixed3D;
            LblTipoPersona.ForeColor = Color.Blue;
            LblTipoPersona.Location = new Point(309, 30);
            LblTipoPersona.Name = "LblTipoPersona";
            LblTipoPersona.Size = new Size(170, 26);
            LblTipoPersona.TabIndex = 15;
            LblTipoPersona.Text = "TipoPersona";
            LblTipoPersona.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(10, 30);
            label1.Name = "label1";
            label1.Size = new Size(88, 18);
            label1.TabIndex = 0;
            label1.Text = "Documento:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(10, 70);
            label2.Name = "label2";
            label2.Size = new Size(65, 18);
            label2.TabIndex = 1;
            label2.Text = "Nombre:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(10, 110);
            label3.Name = "label3";
            label3.Size = new Size(90, 18);
            label3.TabIndex = 2;
            label3.Text = "Ap. Paterno:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(250, 110);
            label4.Name = "label4";
            label4.Size = new Size(102, 18);
            label4.TabIndex = 3;
            label4.Text = "Ap. Paterno:";
            // 
            // CoTipoDocumento
            // 
            CoTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            CoTipoDocumento.FormattingEnabled = true;
            CoTipoDocumento.Location = new Point(100, 30);
            CoTipoDocumento.Name = "CoTipoDocumento";
            CoTipoDocumento.Size = new Size(80, 26);
            CoTipoDocumento.TabIndex = 4;
            // 
            // NuDocumento
            // 
            NuDocumento.Location = new Point(183, 30);
            NuDocumento.MaxLength = 20;
            NuDocumento.Name = "NuDocumento";
            NuDocumento.Size = new Size(120, 26);
            NuDocumento.TabIndex = 5;
            // 
            // NoPersona
            // 
            NoPersona.Location = new Point(100, 70);
            NoPersona.MaxLength = 200;
            NoPersona.Name = "NoPersona";
            NoPersona.Size = new Size(380, 26);
            NoPersona.TabIndex = 6;
            NoPersona.Tag = "Ingrese Nombre";
            // 
            // NoApellidoP
            // 
            NoApellidoP.Location = new Point(100, 110);
            NoApellidoP.MaxLength = 40;
            NoApellidoP.Name = "NoApellidoP";
            NoApellidoP.Size = new Size(140, 26);
            NoApellidoP.TabIndex = 7;
            // 
            // FeNacimiento
            // 
            FeNacimiento.Checked = false;
            FeNacimiento.Format = DateTimePickerFormat.Short;
            FeNacimiento.Location = new Point(100, 150);
            FeNacimiento.Name = "FeNacimiento";
            FeNacimiento.ShowCheckBox = true;
            FeNacimiento.Size = new Size(140, 26);
            FeNacimiento.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(10, 150);
            label5.Name = "label5";
            label5.Size = new Size(82, 18);
            label5.TabIndex = 10;
            label5.Text = "Fecha Nac.";
            // 
            // CoEstadoCivil
            // 
            CoEstadoCivil.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEstadoCivil.FormattingEnabled = true;
            CoEstadoCivil.Location = new Point(100, 190);
            CoEstadoCivil.Name = "CoEstadoCivil";
            CoEstadoCivil.Size = new Size(140, 26);
            CoEstadoCivil.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(250, 150);
            label6.Name = "label6";
            label6.Size = new Size(45, 18);
            label6.TabIndex = 11;
            label6.Text = "Sexo:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(10, 190);
            label7.Name = "label7";
            label7.Size = new Size(85, 18);
            label7.TabIndex = 13;
            label7.Text = "Estado Civil:";
            // 
            // CoSexo
            // 
            CoSexo.DropDownStyle = ComboBoxStyle.DropDownList;
            CoSexo.FormattingEnabled = true;
            CoSexo.Location = new Point(350, 150);
            CoSexo.Name = "CoSexo";
            CoSexo.Size = new Size(130, 26);
            CoSexo.TabIndex = 12;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnPersonaGraba);
            groupBox4.Controls.Add(BtnSale);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Location = new Point(501, 3);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(115, 534);
            groupBox4.TabIndex = 28;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnPersonaGraba
            // 
            BtnPersonaGraba.Location = new Point(9, 25);
            BtnPersonaGraba.Name = "BtnPersonaGraba";
            BtnPersonaGraba.Size = new Size(100, 30);
            BtnPersonaGraba.TabIndex = 7;
            BtnPersonaGraba.Text = "Grabar";
            BtnPersonaGraba.UseVisualStyleBackColor = true;
            BtnPersonaGraba.Click += BtnPersonaGraba_Click;
            // 
            // BtnSale
            // 
            BtnSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnSale.Location = new Point(6, 491);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(100, 30);
            BtnSale.TabIndex = 6;
            BtnSale.Text = "Salir";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(NoReferencia);
            groupBox2.Controls.Add(CoDepartamento);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(NoDireccion);
            groupBox2.Controls.Add(CoProvincia);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(CoDistrito);
            groupBox2.Location = new Point(0, 240);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(490, 180);
            groupBox2.TabIndex = 26;
            groupBox2.TabStop = false;
            groupBox2.Text = "Dirección:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(10, 80);
            label8.Name = "label8";
            label8.Size = new Size(107, 18);
            label8.TabIndex = 15;
            label8.Text = "Departamento:";
            // 
            // NoReferencia
            // 
            NoReferencia.Location = new Point(100, 140);
            NoReferencia.MaxLength = 250;
            NoReferencia.Name = "NoReferencia";
            NoReferencia.Size = new Size(380, 26);
            NoReferencia.TabIndex = 24;
            // 
            // CoDepartamento
            // 
            CoDepartamento.DropDownStyle = ComboBoxStyle.DropDownList;
            CoDepartamento.FormattingEnabled = true;
            CoDepartamento.Location = new Point(10, 100);
            CoDepartamento.Name = "CoDepartamento";
            CoDepartamento.Size = new Size(140, 26);
            CoDepartamento.TabIndex = 16;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label11.Location = new Point(10, 140);
            label11.Name = "label11";
            label11.Size = new Size(81, 18);
            label11.TabIndex = 23;
            label11.Text = "Referencia:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(160, 80);
            label9.Name = "label9";
            label9.Size = new Size(69, 18);
            label9.TabIndex = 17;
            label9.Text = "Provincia:";
            // 
            // NoDireccion
            // 
            NoDireccion.Location = new Point(10, 22);
            NoDireccion.MaxLength = 300;
            NoDireccion.Multiline = true;
            NoDireccion.Name = "NoDireccion";
            NoDireccion.Size = new Size(470, 50);
            NoDireccion.TabIndex = 22;
            // 
            // CoProvincia
            // 
            CoProvincia.DropDownStyle = ComboBoxStyle.DropDownList;
            CoProvincia.FormattingEnabled = true;
            CoProvincia.Location = new Point(160, 100);
            CoProvincia.Name = "CoProvincia";
            CoProvincia.Size = new Size(140, 26);
            CoProvincia.TabIndex = 18;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label10.Location = new Point(310, 80);
            label10.Name = "label10";
            label10.Size = new Size(57, 18);
            label10.TabIndex = 19;
            label10.Text = "Distrito:";
            // 
            // CoDistrito
            // 
            CoDistrito.DropDownStyle = ComboBoxStyle.DropDownList;
            CoDistrito.FormattingEnabled = true;
            CoDistrito.Location = new Point(310, 100);
            CoDistrito.Name = "CoDistrito";
            CoDistrito.Size = new Size(170, 26);
            CoDistrito.TabIndex = 20;
            // 
            // GrpContacto
            // 
            GrpContacto.Controls.Add(NoCorreoElectronico);
            GrpContacto.Controls.Add(LblNoCorreoElectronico);
            GrpContacto.Controls.Add(NoTelefonoFijo);
            GrpContacto.Controls.Add(LblNoTelefonoFijo);
            GrpContacto.Controls.Add(NoTelefonoMovil);
            GrpContacto.Controls.Add(LblNoTelefonoMovil);
            GrpContacto.Location = new Point(0, 430);
            GrpContacto.Name = "GrpContacto";
            GrpContacto.Size = new Size(490, 90);
            GrpContacto.TabIndex = 27;
            GrpContacto.TabStop = false;
            GrpContacto.Text = "Contacto:";
            // 
            // NoCorreoElectronico
            // 
            NoCorreoElectronico.Location = new Point(330, 50);
            NoCorreoElectronico.MaxLength = 20;
            NoCorreoElectronico.Name = "NoCorreoElectronico";
            NoCorreoElectronico.Size = new Size(150, 26);
            NoCorreoElectronico.TabIndex = 28;
            // 
            // LblNoCorreoElectronico
            // 
            LblNoCorreoElectronico.AutoSize = true;
            LblNoCorreoElectronico.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblNoCorreoElectronico.Location = new Point(330, 30);
            LblNoCorreoElectronico.Name = "LblNoCorreoElectronico";
            LblNoCorreoElectronico.Size = new Size(129, 18);
            LblNoCorreoElectronico.TabIndex = 27;
            LblNoCorreoElectronico.Text = "Correo electrónico:";
            // 
            // NoTelefonoFijo
            // 
            NoTelefonoFijo.Location = new Point(170, 50);
            NoTelefonoFijo.MaxLength = 20;
            NoTelefonoFijo.Name = "NoTelefonoFijo";
            NoTelefonoFijo.Size = new Size(150, 26);
            NoTelefonoFijo.TabIndex = 26;
            // 
            // LblNoTelefonoFijo
            // 
            LblNoTelefonoFijo.AutoSize = true;
            LblNoTelefonoFijo.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblNoTelefonoFijo.Location = new Point(170, 30);
            LblNoTelefonoFijo.Name = "LblNoTelefonoFijo";
            LblNoTelefonoFijo.Size = new Size(94, 18);
            LblNoTelefonoFijo.TabIndex = 25;
            LblNoTelefonoFijo.Text = "Teléfono fijo:";
            // 
            // NoTelefonoMovil
            // 
            NoTelefonoMovil.Location = new Point(10, 50);
            NoTelefonoMovil.MaxLength = 20;
            NoTelefonoMovil.Name = "NoTelefonoMovil";
            NoTelefonoMovil.Size = new Size(150, 26);
            NoTelefonoMovil.TabIndex = 24;
            // 
            // LblNoTelefonoMovil
            // 
            LblNoTelefonoMovil.AutoSize = true;
            LblNoTelefonoMovil.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblNoTelefonoMovil.Location = new Point(10, 30);
            LblNoTelefonoMovil.Name = "LblNoTelefonoMovil";
            LblNoTelefonoMovil.Size = new Size(108, 18);
            LblNoTelefonoMovil.TabIndex = 23;
            LblNoTelefonoMovil.Text = "Teléfono movil:";
            // 
            // TabPersona
            // 
            TabPersona.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TabPersona.Controls.Add(TabPersonaDatoPrinccipal);
            TabPersona.Controls.Add(TabPersonaContacto);
            TabPersona.Controls.Add(MnuPersonaTrabajo);
            TabPersona.Controls.Add(TabPersonaContrato);
            TabPersona.Controls.Add(TabPersonaDescendiente);
            TabPersona.Controls.Add(TabPersonaRol);
            TabPersona.Location = new Point(0, 0);
            TabPersona.Name = "TabPersona";
            TabPersona.SelectedIndex = 0;
            TabPersona.Size = new Size(627, 571);
            TabPersona.TabIndex = 29;
            TabPersona.SelectedIndexChanged += TabPersona_SelectedIndexChanged;
            // 
            // MnuPersonaTrabajo
            // 
            MnuPersonaTrabajo.Controls.Add(groupBox7);
            MnuPersonaTrabajo.Controls.Add(SsIngresoMensual);
            MnuPersonaTrabajo.Controls.Add(label13);
            MnuPersonaTrabajo.Location = new Point(4, 24);
            MnuPersonaTrabajo.Name = "MnuPersonaTrabajo";
            MnuPersonaTrabajo.Padding = new Padding(3);
            MnuPersonaTrabajo.Size = new Size(619, 543);
            MnuPersonaTrabajo.TabIndex = 4;
            MnuPersonaTrabajo.Text = "Trabajo";
            MnuPersonaTrabajo.UseVisualStyleBackColor = true;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(BtnPersonaTrabajoGraba);
            groupBox7.Controls.Add(BtnPersonaTrabajoSale);
            groupBox7.Dock = DockStyle.Right;
            groupBox7.Location = new Point(501, 3);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(115, 537);
            groupBox7.TabIndex = 29;
            groupBox7.TabStop = false;
            groupBox7.Text = "Opciones";
            // 
            // BtnPersonaTrabajoGraba
            // 
            BtnPersonaTrabajoGraba.Location = new Point(9, 25);
            BtnPersonaTrabajoGraba.Name = "BtnPersonaTrabajoGraba";
            BtnPersonaTrabajoGraba.Size = new Size(100, 30);
            BtnPersonaTrabajoGraba.TabIndex = 7;
            BtnPersonaTrabajoGraba.Text = "Grabar";
            BtnPersonaTrabajoGraba.UseVisualStyleBackColor = true;
            // 
            // BtnPersonaTrabajoSale
            // 
            BtnPersonaTrabajoSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnPersonaTrabajoSale.Location = new Point(10, 493);
            BtnPersonaTrabajoSale.Name = "BtnPersonaTrabajoSale";
            BtnPersonaTrabajoSale.Size = new Size(100, 30);
            BtnPersonaTrabajoSale.TabIndex = 6;
            BtnPersonaTrabajoSale.Text = "Salir";
            BtnPersonaTrabajoSale.UseVisualStyleBackColor = true;
            BtnPersonaTrabajoSale.Click += BtnPersonaTrabajoSale_Click;
            // 
            // SsIngresoMensual
            // 
            SsIngresoMensual.Location = new Point(148, 15);
            SsIngresoMensual.MaxLength = 40;
            SsIngresoMensual.Name = "SsIngresoMensual";
            SsIngresoMensual.Size = new Size(130, 26);
            SsIngresoMensual.TabIndex = 10;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(8, 15);
            label13.Name = "label13";
            label13.Size = new Size(136, 18);
            label13.TabIndex = 9;
            label13.Text = "Ingreso Mensual:";
            // 
            // TabPersonaContrato
            // 
            TabPersonaContrato.Controls.Add(GrdContrato);
            TabPersonaContrato.Location = new Point(4, 24);
            TabPersonaContrato.Name = "TabPersonaContrato";
            TabPersonaContrato.Size = new Size(619, 543);
            TabPersonaContrato.TabIndex = 5;
            TabPersonaContrato.Text = "Contrato";
            TabPersonaContrato.UseVisualStyleBackColor = true;
            // 
            // GrdContrato
            // 
            GrdContrato.Dock = DockStyle.Fill;
            GrdContrato.Location = new Point(0, 0);
            GrdContrato.Margin = new Padding(0);
            GrdContrato.Name = "GrdContrato";
            GrdContrato.Size = new Size(619, 543);
            GrdContrato.TabIndex = 0;
            // 
            // TabPersonaDescendiente
            // 
            TabPersonaDescendiente.Controls.Add(groupBox5);
            TabPersonaDescendiente.Controls.Add(GrdPersonaDescendiente);
            TabPersonaDescendiente.Location = new Point(4, 24);
            TabPersonaDescendiente.Name = "TabPersonaDescendiente";
            TabPersonaDescendiente.Size = new Size(619, 543);
            TabPersonaDescendiente.TabIndex = 3;
            TabPersonaDescendiente.Text = "Descendiente";
            TabPersonaDescendiente.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(BtnPersonaDescendienteSale);
            groupBox5.Dock = DockStyle.Right;
            groupBox5.Location = new Point(504, 0);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(115, 543);
            groupBox5.TabIndex = 29;
            groupBox5.TabStop = false;
            groupBox5.Text = "Opciones";
            // 
            // BtnPersonaDescendienteSale
            // 
            BtnPersonaDescendienteSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnPersonaDescendienteSale.Location = new Point(10, 505);
            BtnPersonaDescendienteSale.Name = "BtnPersonaDescendienteSale";
            BtnPersonaDescendienteSale.Size = new Size(100, 30);
            BtnPersonaDescendienteSale.TabIndex = 6;
            BtnPersonaDescendienteSale.Text = "Salir";
            BtnPersonaDescendienteSale.UseVisualStyleBackColor = true;
            BtnPersonaDescendienteSale.Click += BtnPersonaDescendienteSale_Click;
            // 
            // GrdPersonaDescendiente
            // 
            GrdPersonaDescendiente.Location = new Point(0, 0);
            GrdPersonaDescendiente.Margin = new Padding(0);
            GrdPersonaDescendiente.Name = "GrdPersonaDescendiente";
            GrdPersonaDescendiente.Size = new Size(490, 540);
            GrdPersonaDescendiente.TabIndex = 0;
            // 
            // TabPersonaRol
            // 
            TabPersonaRol.BackColor = Color.Transparent;
            TabPersonaRol.Controls.Add(GrdRol);
            TabPersonaRol.Controls.Add(groupBox3);
            TabPersonaRol.Location = new Point(4, 27);
            TabPersonaRol.Name = "TabPersonaRol";
            TabPersonaRol.Padding = new Padding(3);
            TabPersonaRol.Size = new Size(619, 540);
            TabPersonaRol.TabIndex = 2;
            TabPersonaRol.Text = "Roles";
            // 
            // GrdRol
            // 
            GrdRol.Location = new Point(0, 0);
            GrdRol.Margin = new Padding(0);
            GrdRol.Name = "GrdRol";
            GrdRol.Size = new Size(490, 540);
            GrdRol.TabIndex = 30;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(BtnTipoPersonaGraba);
            groupBox3.Controls.Add(BtnTipoPersonaSale);
            groupBox3.Dock = DockStyle.Right;
            groupBox3.Location = new Point(501, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(115, 534);
            groupBox3.TabIndex = 29;
            groupBox3.TabStop = false;
            groupBox3.Text = "Opciones";
            // 
            // BtnTipoPersonaGraba
            // 
            BtnTipoPersonaGraba.Location = new Point(6, 25);
            BtnTipoPersonaGraba.Name = "BtnTipoPersonaGraba";
            BtnTipoPersonaGraba.Size = new Size(100, 30);
            BtnTipoPersonaGraba.TabIndex = 7;
            BtnTipoPersonaGraba.Text = "Grabar";
            BtnTipoPersonaGraba.UseVisualStyleBackColor = true;
            BtnTipoPersonaGraba.Click += BtnTipoPersonaGraba_Click;
            // 
            // BtnTipoPersonaSale
            // 
            BtnTipoPersonaSale.Location = new Point(10, 494);
            BtnTipoPersonaSale.Name = "BtnTipoPersonaSale";
            BtnTipoPersonaSale.Size = new Size(100, 30);
            BtnTipoPersonaSale.TabIndex = 6;
            BtnTipoPersonaSale.Text = "Salir";
            BtnTipoPersonaSale.UseVisualStyleBackColor = true;
            BtnTipoPersonaSale.Click += BtnTipoPersonaSale_Click;
            // 
            // MnuPersonaDescendiente
            // 
            MnuPersonaDescendiente.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            MnuPersonaDescendiente.Name = "MnuPersonaDescendiente";
            MnuPersonaDescendiente.Size = new Size(61, 4);
            // 
            // FrmPersonaGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(627, 571);
            Controls.Add(TabPersona);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmPersonaGetById";
            Text = "Persona";
            Load += FrmPersonaGetById_Load;
            TabPersonaContacto.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            TabPersonaDatoPrinccipal.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            GrpContacto.ResumeLayout(false);
            GrpContacto.PerformLayout();
            TabPersona.ResumeLayout(false);
            MnuPersonaTrabajo.ResumeLayout(false);
            MnuPersonaTrabajo.PerformLayout();
            groupBox7.ResumeLayout(false);
            TabPersonaContrato.ResumeLayout(false);
            TabPersonaDescendiente.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            TabPersonaRol.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabPage TabPersonaContacto;
        private Mozo.Control.MzGrid GrdCorreoElectronico;
        private Mozo.Control.MzGrid GrdTelefonoFijo;
        private Mozo.Control.MzGrid GrdTelefonoMovil;
        private TabPage TabPersonaDatoPrinccipal;
        private GroupBox groupBox1;
        private TextBox NoApellidoM;
        private Label LblTipoPersona;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox CoTipoDocumento;
        private TextBox NuDocumento;
        private TextBox NoPersona;
        private TextBox NoApellidoP;
        private DateTimePicker FeNacimiento;
        private Label label5;
        private ComboBox CoEstadoCivil;
        private Label label6;
        private Label label7;
        private ComboBox CoSexo;
        private GroupBox groupBox4;
        private Button BtnPersonaGraba;
        private Button BtnSale;
        private GroupBox groupBox2;
        private Label label8;
        private TextBox NoReferencia;
        private ComboBox CoDepartamento;
        private Label label11;
        private Label label9;
        private TextBox NoDireccion;
        private ComboBox CoProvincia;
        private Label label10;
        private ComboBox CoDistrito;
        private GroupBox GrpContacto;
        private TextBox NoCorreoElectronico;
        private Label LblNoCorreoElectronico;
        private TextBox NoTelefonoFijo;
        private Label LblNoTelefonoFijo;
        private TextBox NoTelefonoMovil;
        private Label LblNoTelefonoMovil;
        private TabControl TabPersona;
        private TabPage TabPersonaRol;
        private GroupBox groupBox3;
        private Button BtnTipoPersonaGraba;
        private Button BtnTipoPersonaSale;
        private TabPage TabPersonaDescendiente;
        private GroupBox groupBox5;
        private Button BtnPersonaDescendienteSale;
        private Mozo.Control.MzGrid GrdPersonaDescendiente;
        private GroupBox groupBox6;
        private Button BtnTelCorSale;
        private Label NoTipoDescendiente;
        private Label label12;
        private ContextMenuStrip MnuPersonaDescendiente;
        private TabPage MnuPersonaTrabajo;
        private TextBox SsIngresoMensual;
        private Label label13;
        private GroupBox groupBox7;
        private Button BtnPersonaTrabajoGraba;
        private Button BtnPersonaTrabajoSale;
        private Mozo.Control.MzGrid GrdRol;
        private TabPage TabPersonaContrato;
        private Mozo.Control.MzGrid GrdContrato;
    }
}