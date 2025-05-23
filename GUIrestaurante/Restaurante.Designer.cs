namespace GUIrestaurante
{
    partial class Restaurante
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Restaurante));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtClave = new System.Windows.Forms.TextBox();
            this.lkbRecuperar = new System.Windows.Forms.LinkLabel();
            this.btEnviar = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.pctCerrarSesion = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pctCerrarSesion)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(497, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(300, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "Inicion de Sesión ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(66, 190);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Usuario:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(82, 258);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "Clave: ";
            // 
            // txtUsuario
            // 
            this.txtUsuario.Location = new System.Drawing.Point(164, 187);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(437, 35);
            this.txtUsuario.TabIndex = 3;
            // 
            // txtClave
            // 
            this.txtClave.Location = new System.Drawing.Point(164, 252);
            this.txtClave.Name = "txtClave";
            this.txtClave.PasswordChar = '*';
            this.txtClave.Size = new System.Drawing.Size(311, 35);
            this.txtClave.TabIndex = 4;
            // 
            // lkbRecuperar
            // 
            this.lkbRecuperar.AutoSize = true;
            this.lkbRecuperar.Location = new System.Drawing.Point(107, 365);
            this.lkbRecuperar.Name = "lkbRecuperar";
            this.lkbRecuperar.Size = new System.Drawing.Size(193, 29);
            this.lkbRecuperar.TabIndex = 5;
            this.lkbRecuperar.TabStop = true;
            this.lkbRecuperar.Text = "Recuperar Clave";
            // 
            // btEnviar
            // 
            this.btEnviar.Location = new System.Drawing.Point(901, 212);
            this.btEnviar.Name = "btEnviar";
            this.btEnviar.Size = new System.Drawing.Size(108, 60);
            this.btEnviar.TabIndex = 6;
            this.btEnviar.Text = "Enviar";
            this.btEnviar.UseVisualStyleBackColor = true;
            this.btEnviar.Click += new System.EventHandler(this.btEnviar_Click);
            this.btEnviar.Enter += new System.EventHandler(this.btnEnviar_Enter);
            // 
            // btnBorrar
            // 
            this.btnBorrar.Location = new System.Drawing.Point(900, 294);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(109, 66);
            this.btnBorrar.TabIndex = 7;
            this.btnBorrar.Text = "Borrar";
            this.btnBorrar.UseVisualStyleBackColor = true;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // pctCerrarSesion
            // 
            this.pctCerrarSesion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pctCerrarSesion.Image = ((System.Drawing.Image)(resources.GetObject("pctCerrarSesion.Image")));
            this.pctCerrarSesion.Location = new System.Drawing.Point(901, 392);
            this.pctCerrarSesion.Name = "pctCerrarSesion";
            this.pctCerrarSesion.Size = new System.Drawing.Size(94, 90);
            this.pctCerrarSesion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pctCerrarSesion.TabIndex = 8;
            this.pctCerrarSesion.TabStop = false;
            this.pctCerrarSesion.Click += new System.EventHandler(this.pctCerrarSesion_Click);
            // 
            // Restaurante
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.CadetBlue;
            this.ClientSize = new System.Drawing.Size(1200, 703);
            this.Controls.Add(this.pctCerrarSesion);
            this.Controls.Add(this.btnBorrar);
            this.Controls.Add(this.btEnviar);
            this.Controls.Add(this.lkbRecuperar);
            this.Controls.Add(this.txtClave);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Restaurante";
            this.Text = "App Restaurante";
            ((System.ComponentModel.ISupportInitialize)(this.pctCerrarSesion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.TextBox txtClave;
        private System.Windows.Forms.LinkLabel lkbRecuperar;
        private System.Windows.Forms.Button btEnviar;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.PictureBox pctCerrarSesion;
    }
}