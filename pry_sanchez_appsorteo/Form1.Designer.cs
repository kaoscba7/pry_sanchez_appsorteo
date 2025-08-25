namespace pry_sanchez_appsorteo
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
            btmRegistar = new Button();
            txtSorteo = new TextBox();
            txtCantidad_Particiapntes = new TextBox();
            lblSorteo_de_moto = new Label();
            lblFecha_de_sorteo = new Label();
            lblCantidada_de_participantes = new Label();
            txtdateTimePicker1 = new DateTimePicker();
            SuspendLayout();
            // 
            // btmRegistar
            // 
            btmRegistar.Location = new Point(240, 257);
            btmRegistar.Name = "btmRegistar";
            btmRegistar.Size = new Size(110, 31);
            btmRegistar.TabIndex = 0;
            btmRegistar.Text = "registrar";
            btmRegistar.UseVisualStyleBackColor = true;
            btmRegistar.Click += button1_Click;
            // 
            // txtSorteo
            // 
            txtSorteo.Location = new Point(131, 48);
            txtSorteo.Name = "txtSorteo";
            txtSorteo.Size = new Size(181, 23);
            txtSorteo.TabIndex = 1;
            txtSorteo.TextChanged += textBox1_TextChanged;
            // 
            // txtCantidad_Particiapntes
            // 
            txtCantidad_Particiapntes.Location = new Point(160, 173);
            txtCantidad_Particiapntes.Name = "txtCantidad_Particiapntes";
            txtCantidad_Particiapntes.Size = new Size(52, 23);
            txtCantidad_Particiapntes.TabIndex = 3;
            txtCantidad_Particiapntes.TextChanged += txtcantidad_TextChanged;
            // 
            // lblSorteo_de_moto
            // 
            lblSorteo_de_moto.AutoSize = true;
            lblSorteo_de_moto.Location = new Point(12, 56);
            lblSorteo_de_moto.Name = "lblSorteo_de_moto";
            lblSorteo_de_moto.Size = new Size(106, 15);
            lblSorteo_de_moto.TabIndex = 4;
            lblSorteo_de_moto.Text = "Nombre del sorteo";
            // 
            // lblFecha_de_sorteo
            // 
            lblFecha_de_sorteo.AutoSize = true;
            lblFecha_de_sorteo.Location = new Point(12, 118);
            lblFecha_de_sorteo.Name = "lblFecha_de_sorteo";
            lblFecha_de_sorteo.Size = new Size(93, 15);
            lblFecha_de_sorteo.TabIndex = 5;
            lblFecha_de_sorteo.Text = "Fecha del sorteo";
            // 
            // lblCantidada_de_participantes
            // 
            lblCantidada_de_participantes.AutoSize = true;
            lblCantidada_de_participantes.Location = new Point(12, 181);
            lblCantidada_de_participantes.Name = "lblCantidada_de_participantes";
            lblCantidada_de_participantes.Size = new Size(142, 15);
            lblCantidada_de_participantes.TabIndex = 6;
            lblCantidada_de_participantes.Text = "Cantidad de participantes";
            lblCantidada_de_participantes.Click += label3_Click;
            // 
            // txtdateTimePicker1
            // 
            txtdateTimePicker1.Location = new Point(131, 112);
            txtdateTimePicker1.Name = "txtdateTimePicker1";
            txtdateTimePicker1.Size = new Size(200, 23);
            txtdateTimePicker1.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(397, 310);
            Controls.Add(txtdateTimePicker1);
            Controls.Add(lblCantidada_de_participantes);
            Controls.Add(lblFecha_de_sorteo);
            Controls.Add(lblSorteo_de_moto);
            Controls.Add(txtCantidad_Particiapntes);
            Controls.Add(txtSorteo);
            Controls.Add(btmRegistar);
            Name = "Form1";
            Text = "sorteo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btmRegistar;
        private TextBox txtSorteo;
        private TextBox txtCantidad_Particiapntes;
        private Label lblSorteo_de_moto;
        private Label lblFecha_de_sorteo;
        private Label lblCantidada_de_participantes;
        private DateTimePicker txtdateTimePicker1;
    }
}
