namespace Almacen_La_Economia_Examen_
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
            label1 = new Label();
            txtCodigo = new TextBox();
            label2 = new Label();
            txtCosto = new TextBox();
            label3 = new Label();
            txtProducto = new TextBox();
            txtExistencia = new TextBox();
            label4 = new Label();
            label5 = new Label();
            txtMinimo = new TextBox();
            label6 = new Label();
            txtMovimiento = new TextBox();
            btnRegistrar = new Button();
            label7 = new Label();
            btnAplicar = new Button();
            btnProductoNuevo = new Button();
            btnLimpiar = new Button();
            errorProvider1 = new ErrorProvider(components);
            rbtEntrada = new RadioButton();
            rbtSalida = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(9, 17);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 0;
            label1.Text = "Codigo:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(64, 14);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(100, 23);
            txtCodigo.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 64);
            label2.Name = "label2";
            label2.Size = new Size(41, 15);
            label2.TabIndex = 2;
            label2.Text = "Costo:";
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(64, 58);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(100, 23);
            txtCosto.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(200, 19);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 4;
            label3.Text = "Producto";
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(262, 14);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(273, 23);
            txtProducto.TabIndex = 5;
            // 
            // txtExistencia
            // 
            txtExistencia.Location = new Point(265, 61);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(100, 23);
            txtExistencia.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(200, 61);
            label4.Name = "label4";
            label4.Size = new Size(59, 15);
            label4.TabIndex = 7;
            label4.Text = "Existencia";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(380, 64);
            label5.Name = "label5";
            label5.Size = new Size(49, 15);
            label5.TabIndex = 8;
            label5.Text = "Minimo";
            // 
            // txtMinimo
            // 
            txtMinimo.Location = new Point(435, 61);
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(100, 23);
            txtMinimo.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 114);
            label6.Name = "label6";
            label6.Size = new Size(72, 15);
            label6.TabIndex = 10;
            label6.Text = "Movimiento";
            // 
            // txtMovimiento
            // 
            txtMovimiento.Location = new Point(93, 111);
            txtMovimiento.Name = "txtMovimiento";
            txtMovimiento.Size = new Size(100, 23);
            txtMovimiento.TabIndex = 11;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(9, 183);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(75, 31);
            btnRegistrar.TabIndex = 12;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(16, 153);
            label7.Name = "label7";
            label7.Size = new Size(38, 15);
            label7.TabIndex = 13;
            label7.Text = "label7";
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(90, 183);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(83, 31);
            btnAplicar.TabIndex = 14;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;
            btnAplicar.Click += btnAplicar_Click;
            // 
            // btnProductoNuevo
            // 
            btnProductoNuevo.Location = new Point(183, 183);
            btnProductoNuevo.Name = "btnProductoNuevo";
            btnProductoNuevo.Size = new Size(110, 31);
            btnProductoNuevo.TabIndex = 15;
            btnProductoNuevo.Text = "Nuevo Producto";
            btnProductoNuevo.UseVisualStyleBackColor = true;
            btnProductoNuevo.Click += btnProductoNuevo_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(446, 183);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(74, 31);
            btnLimpiar.TabIndex = 16;
            btnLimpiar.Text = "Salir";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // rbtEntrada
            // 
            rbtEntrada.AutoSize = true;
            rbtEntrada.Location = new Point(202, 117);
            rbtEntrada.Name = "rbtEntrada";
            rbtEntrada.Size = new Size(65, 19);
            rbtEntrada.TabIndex = 17;
            rbtEntrada.TabStop = true;
            rbtEntrada.Text = "Entrada";
            rbtEntrada.UseVisualStyleBackColor = true;
            // 
            // rbtSalida
            // 
            rbtSalida.AutoSize = true;
            rbtSalida.Location = new Point(273, 117);
            rbtSalida.Name = "rbtSalida";
            rbtSalida.Size = new Size(56, 19);
            rbtSalida.TabIndex = 18;
            rbtSalida.TabStop = true;
            rbtSalida.Text = "Salida";
            rbtSalida.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(551, 221);
            Controls.Add(rbtSalida);
            Controls.Add(rbtEntrada);
            Controls.Add(btnLimpiar);
            Controls.Add(btnProductoNuevo);
            Controls.Add(btnAplicar);
            Controls.Add(label7);
            Controls.Add(btnRegistrar);
            Controls.Add(txtMovimiento);
            Controls.Add(label6);
            Controls.Add(txtMinimo);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtExistencia);
            Controls.Add(txtProducto);
            Controls.Add(label3);
            Controls.Add(txtCosto);
            Controls.Add(label2);
            Controls.Add(txtCodigo);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private TextBox textBox2;
        private Label label3;
        private TextBox textBox3;
        private TextBox txtExistencia;
        private Label label4;
        private Label label5;
        private TextBox txtMinimo;
        private Label label6;

        private TextBox txtCodigo;
        private TextBox txtCosto;
        private TextBox txtProducto;
        private TextBox txtMovimiento;
        private Button btnRegistrar;
        private Label label7;
        private Button btnAplicar;
        private Button btnProductoNuevo;
        private Button btnLimpiar;
        private ErrorProvider errorProvider1;
        private RadioButton rbtSalida;
        private RadioButton rbtEntrada;
    }
}
