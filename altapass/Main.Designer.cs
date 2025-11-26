
namespace altapass
{
    partial class Main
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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.cbBases = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDetalle = new System.Windows.Forms.TextBox();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtPuerto = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.txtServer = new System.Windows.Forms.ComboBox();
            this.btnConectar = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.gbUsuario = new System.Windows.Forms.GroupBox();
            this.chkSemillaPacking = new System.Windows.Forms.CheckBox();
            this.chkGlobales = new System.Windows.Forms.CheckBox();
            this.btnEstructura = new System.Windows.Forms.Button();
            this.cbSemilla = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel3 = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.rbBase = new System.Windows.Forms.RadioButton();
            this.rbUsuario = new System.Windows.Forms.RadioButton();
            this.txtUsuarioPrueba = new System.Windows.Forms.TextBox();
            this.cbxSemillaSimulador = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lbTipoPrueba = new System.Windows.Forms.Label();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.txtDetalleSimulador = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.gbUsuario.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbBases
            // 
            this.cbBases.Enabled = false;
            this.cbBases.FormattingEnabled = true;
            this.cbBases.Location = new System.Drawing.Point(92, 21);
            this.cbBases.Name = "cbBases";
            this.cbBases.Size = new System.Drawing.Size(198, 21);
            this.cbBases.TabIndex = 5;
            this.cbBases.TextChanged += new System.EventHandler(this.cbBases_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Base de datos";
            // 
            // btnAceptar
            // 
            this.btnAceptar.BackColor = System.Drawing.Color.Beige;
            this.btnAceptar.Enabled = false;
            this.btnAceptar.ForeColor = System.Drawing.Color.Black;
            this.btnAceptar.Location = new System.Drawing.Point(151, 107);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(139, 59);
            this.btnAceptar.TabIndex = 8;
            this.btnAceptar.Text = "&Generar usuario";
            this.btnAceptar.UseVisualStyleBackColor = false;
            this.btnAceptar.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 210);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Detalle proceso";
            // 
            // txtDetalle
            // 
            this.txtDetalle.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.txtDetalle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtDetalle.Location = new System.Drawing.Point(3, 226);
            this.txtDetalle.Multiline = true;
            this.txtDetalle.Name = "txtDetalle";
            this.txtDetalle.ReadOnly = true;
            this.txtDetalle.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetalle.Size = new System.Drawing.Size(602, 158);
            this.txtDetalle.TabIndex = 10;
            // 
            // txtUser
            // 
            this.txtUser.Location = new System.Drawing.Point(74, 51);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(216, 20);
            this.txtUser.TabIndex = 2;
            this.txtUser.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUser_KeyDown);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 54);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Usuario";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 80);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Contraseña";
            // 
            // txtPass
            // 
            this.txtPass.Location = new System.Drawing.Point(74, 77);
            this.txtPass.Name = "txtPass";
            this.txtPass.PasswordChar = '●';
            this.txtPass.Size = new System.Drawing.Size(216, 20);
            this.txtPass.TabIndex = 3;
            this.txtPass.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPass_KeyDown);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtPuerto);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.txtServer);
            this.groupBox1.Controls.Add(this.btnConectar);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtUser);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtPass);
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(296, 176);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "DBA";
            // 
            // txtPuerto
            // 
            this.txtPuerto.Location = new System.Drawing.Point(229, 25);
            this.txtPuerto.Name = "txtPuerto";
            this.txtPuerto.Size = new System.Drawing.Size(61, 20);
            this.txtPuerto.TabIndex = 17;
            this.txtPuerto.Text = "3306";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(185, 28);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(38, 13);
            this.label10.TabIndex = 16;
            this.label10.Text = "Puerto";
            // 
            // button1
            // 
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.Location = new System.Drawing.Point(10, 132);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(42, 34);
            this.button1.TabIndex = 15;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // txtServer
            // 
            this.txtServer.FormattingEnabled = true;
            this.txtServer.Items.AddRange(new object[] {
            "localhost",
            "sistec01.dnsalias.com",
            "sistec02.dnsalias.com",
            "sistec03.dnsalias.com",
            "sistec04.dnsalias.com",
            "sistec06.dnsalias.com",
            "sistec10.dnsalias.com"});
            this.txtServer.Location = new System.Drawing.Point(74, 25);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(105, 21);
            this.txtServer.TabIndex = 1;
            this.txtServer.Text = "localhost";
            // 
            // btnConectar
            // 
            this.btnConectar.BackColor = System.Drawing.Color.Beige;
            this.btnConectar.ForeColor = System.Drawing.Color.Black;
            this.btnConectar.Location = new System.Drawing.Point(90, 132);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(200, 34);
            this.btnConectar.TabIndex = 4;
            this.btnConectar.Text = "&Conectar";
            this.btnConectar.UseVisualStyleBackColor = false;
            this.btnConectar.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 28);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(38, 13);
            this.label7.TabIndex = 14;
            this.label7.Text = "Server";
            // 
            // gbUsuario
            // 
            this.gbUsuario.Controls.Add(this.chkSemillaPacking);
            this.gbUsuario.Controls.Add(this.chkGlobales);
            this.gbUsuario.Controls.Add(this.btnEstructura);
            this.gbUsuario.Controls.Add(this.cbSemilla);
            this.gbUsuario.Controls.Add(this.label3);
            this.gbUsuario.Controls.Add(this.cbBases);
            this.gbUsuario.Controls.Add(this.label1);
            this.gbUsuario.Controls.Add(this.btnAceptar);
            this.gbUsuario.Location = new System.Drawing.Point(305, 3);
            this.gbUsuario.Name = "gbUsuario";
            this.gbUsuario.Size = new System.Drawing.Size(296, 176);
            this.gbUsuario.TabIndex = 14;
            this.gbUsuario.TabStop = false;
            this.gbUsuario.Text = "Generar usuario";
            // 
            // chkSemillaPacking
            // 
            this.chkSemillaPacking.AutoSize = true;
            this.chkSemillaPacking.Location = new System.Drawing.Point(133, 84);
            this.chkSemillaPacking.Name = "chkSemillaPacking";
            this.chkSemillaPacking.Size = new System.Drawing.Size(101, 17);
            this.chkSemillaPacking.TabIndex = 16;
            this.chkSemillaPacking.Text = "Semilla Packing";
            this.chkSemillaPacking.UseVisualStyleBackColor = true;
            this.chkSemillaPacking.CheckedChanged += new System.EventHandler(this.chkSemillaPacking_CheckedChanged);
            // 
            // chkGlobales
            // 
            this.chkGlobales.AutoSize = true;
            this.chkGlobales.Location = new System.Drawing.Point(12, 84);
            this.chkGlobales.Name = "chkGlobales";
            this.chkGlobales.Size = new System.Drawing.Size(115, 17);
            this.chkGlobales.TabIndex = 15;
            this.chkGlobales.Text = "Privilegios globales";
            this.chkGlobales.UseVisualStyleBackColor = true;
            // 
            // btnEstructura
            // 
            this.btnEstructura.BackColor = System.Drawing.SystemColors.Control;
            this.btnEstructura.Enabled = false;
            this.btnEstructura.ForeColor = System.Drawing.Color.Black;
            this.btnEstructura.Location = new System.Drawing.Point(11, 107);
            this.btnEstructura.Name = "btnEstructura";
            this.btnEstructura.Size = new System.Drawing.Size(134, 59);
            this.btnEstructura.TabIndex = 7;
            this.btnEstructura.Text = "&Actualización de estructura";
            this.btnEstructura.UseVisualStyleBackColor = false;
            this.btnEstructura.Click += new System.EventHandler(this.btnEstructura_Click_1);
            // 
            // cbSemilla
            // 
            this.cbSemilla.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSemilla.Enabled = false;
            this.cbSemilla.FormattingEnabled = true;
            this.cbSemilla.Items.AddRange(new object[] {
            "",
            "Semilla 1",
            "Semilla 2",
            "Semilla 3",
            "Semilla 4",
            "Semilla 5",
            "Semilla 6",
            "Semilla 7",
            "Semilla 8",
            "Semilla 9",
            "Semilla 10"});
            this.cbSemilla.Location = new System.Drawing.Point(92, 48);
            this.cbSemilla.Name = "cbSemilla";
            this.cbSemilla.Size = new System.Drawing.Size(198, 21);
            this.cbSemilla.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 51);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Semilla";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(626, 421);
            this.panel1.TabIndex = 15;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(626, 421);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            this.tabControl1.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.tabControl1_Selecting);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.panel2);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(618, 395);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Generación de claves";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.txtDetalle);
            this.panel2.Controls.Add(this.gbUsuario);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(612, 389);
            this.panel2.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.panel3);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(618, 395);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Simulador";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.groupBox3);
            this.panel3.Controls.Add(this.txtDetalleSimulador);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(3, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(612, 389);
            this.panel3.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.panel4);
            this.groupBox3.Controls.Add(this.txtUsuarioPrueba);
            this.groupBox3.Controls.Add(this.cbxSemillaSimulador);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.lbTipoPrueba);
            this.groupBox3.Controls.Add(this.btnGenerar);
            this.groupBox3.Location = new System.Drawing.Point(6, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(599, 132);
            this.groupBox3.TabIndex = 15;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Prueba";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.rbBase);
            this.panel4.Controls.Add(this.rbUsuario);
            this.panel4.Location = new System.Drawing.Point(433, 19);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(118, 53);
            this.panel4.TabIndex = 20;
            // 
            // rbBase
            // 
            this.rbBase.AutoSize = true;
            this.rbBase.Location = new System.Drawing.Point(3, 26);
            this.rbBase.Name = "rbBase";
            this.rbBase.Size = new System.Drawing.Size(100, 17);
            this.rbBase.TabIndex = 20;
            this.rbBase.Text = "Base de prueba";
            this.rbBase.UseVisualStyleBackColor = true;
            this.rbBase.CheckedChanged += new System.EventHandler(this.rbBase_CheckedChanged);
            // 
            // rbUsuario
            // 
            this.rbUsuario.AutoSize = true;
            this.rbUsuario.Location = new System.Drawing.Point(3, 3);
            this.rbUsuario.Name = "rbUsuario";
            this.rbUsuario.Size = new System.Drawing.Size(112, 17);
            this.rbUsuario.TabIndex = 19;
            this.rbUsuario.Text = "Usuario de prueba";
            this.rbUsuario.UseVisualStyleBackColor = true;
            this.rbUsuario.CheckedChanged += new System.EventHandler(this.rbUsuario_CheckedChanged);
            // 
            // txtUsuarioPrueba
            // 
            this.txtUsuarioPrueba.Location = new System.Drawing.Point(109, 21);
            this.txtUsuarioPrueba.Name = "txtUsuarioPrueba";
            this.txtUsuarioPrueba.Size = new System.Drawing.Size(302, 20);
            this.txtUsuarioPrueba.TabIndex = 16;
            // 
            // cbxSemillaSimulador
            // 
            this.cbxSemillaSimulador.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxSemillaSimulador.FormattingEnabled = true;
            this.cbxSemillaSimulador.Items.AddRange(new object[] {
            "",
            "Semilla 1",
            "Semilla 2",
            "Semilla 3",
            "Semilla 4",
            "Semilla 5",
            "Semilla 6",
            "Semilla 7",
            "Semilla 8",
            "Semilla 9",
            "Semilla 10"});
            this.cbxSemillaSimulador.Location = new System.Drawing.Point(109, 48);
            this.cbxSemillaSimulador.Name = "cbxSemillaSimulador";
            this.cbxSemillaSimulador.Size = new System.Drawing.Size(302, 21);
            this.cbxSemillaSimulador.TabIndex = 17;
            this.cbxSemillaSimulador.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbxSemillaSimulador_KeyDown);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(9, 51);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(40, 13);
            this.label8.TabIndex = 3;
            this.label8.Text = "Semilla";
            // 
            // lbTipoPrueba
            // 
            this.lbTipoPrueba.AutoSize = true;
            this.lbTipoPrueba.Location = new System.Drawing.Point(9, 24);
            this.lbTipoPrueba.Name = "lbTipoPrueba";
            this.lbTipoPrueba.Size = new System.Drawing.Size(94, 13);
            this.lbTipoPrueba.TabIndex = 1;
            this.lbTipoPrueba.Text = "Usuario de prueba";
            // 
            // btnGenerar
            // 
            this.btnGenerar.BackColor = System.Drawing.Color.Beige;
            this.btnGenerar.ForeColor = System.Drawing.Color.Black;
            this.btnGenerar.Location = new System.Drawing.Point(168, 85);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(113, 32);
            this.btnGenerar.TabIndex = 18;
            this.btnGenerar.Text = "Generar";
            this.btnGenerar.UseVisualStyleBackColor = false;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // 
            // txtDetalleSimulador
            // 
            this.txtDetalleSimulador.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.txtDetalleSimulador.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtDetalleSimulador.Location = new System.Drawing.Point(3, 226);
            this.txtDetalleSimulador.Multiline = true;
            this.txtDetalleSimulador.Name = "txtDetalleSimulador";
            this.txtDetalleSimulador.ReadOnly = true;
            this.txtDetalleSimulador.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetalleSimulador.Size = new System.Drawing.Size(602, 158);
            this.txtDetalleSimulador.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(3, 210);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Detalle proceso";
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(626, 421);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Altapass v1.09 (21/11/25)";
            this.Load += new System.EventHandler(this.Main_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gbUsuario.ResumeLayout(false);
            this.gbUsuario.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cbBases;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDetalle;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox gbUsuario;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbSemilla;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox txtServer;
        private System.Windows.Forms.Button btnEstructura;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.CheckBox chkGlobales;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txtDetalleSimulador;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox cbxSemillaSimulador;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lbTipoPrueba;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.TextBox txtUsuarioPrueba;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox chkSemillaPacking;
        private System.Windows.Forms.TextBox txtPuerto;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.RadioButton rbUsuario;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.RadioButton rbBase;
    }
}

