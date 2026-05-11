namespace FOR
{
    partial class Form1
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
            this.nombrelb = new System.Windows.Forms.Label();
            this.apellidoslb = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Encolarbt = new System.Windows.Forms.Button();
            this.Descencolarbt = new System.Windows.Forms.Button();
            this.prioridadcheck = new System.Windows.Forms.CheckBox();
            this.texNombre = new System.Windows.Forms.TextBox();
            this.textApellitos = new System.Windows.Forms.TextBox();
            this.textEdad = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // nombrelb
            // 
            this.nombrelb.AutoSize = true;
            this.nombrelb.Location = new System.Drawing.Point(76, 70);
            this.nombrelb.Name = "nombrelb";
            this.nombrelb.Size = new System.Drawing.Size(49, 13);
            this.nombrelb.TabIndex = 0;
            this.nombrelb.Text = "Nombres";
            this.nombrelb.Click += new System.EventHandler(this.label1_Click);
            // 
            // apellidoslb
            // 
            this.apellidoslb.AutoSize = true;
            this.apellidoslb.Location = new System.Drawing.Point(76, 123);
            this.apellidoslb.Name = "apellidoslb";
            this.apellidoslb.Size = new System.Drawing.Size(49, 13);
            this.apellidoslb.TabIndex = 1;
            this.apellidoslb.Text = "Apellidos";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(76, 185);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Edad";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // Encolarbt
            // 
            this.Encolarbt.Location = new System.Drawing.Point(79, 248);
            this.Encolarbt.Name = "Encolarbt";
            this.Encolarbt.Size = new System.Drawing.Size(75, 23);
            this.Encolarbt.TabIndex = 3;
            this.Encolarbt.Text = "Encolar";
            this.Encolarbt.UseVisualStyleBackColor = true;
            // 
            // Descencolarbt
            // 
            this.Descencolarbt.Location = new System.Drawing.Point(366, 248);
            this.Descencolarbt.Name = "Descencolarbt";
            this.Descencolarbt.Size = new System.Drawing.Size(75, 23);
            this.Descencolarbt.TabIndex = 4;
            this.Descencolarbt.Text = "Descensolar";
            this.Descencolarbt.UseVisualStyleBackColor = true;
            this.Descencolarbt.Click += new System.EventHandler(this.button2_Click);
            // 
            // prioridadcheck
            // 
            this.prioridadcheck.AutoSize = true;
            this.prioridadcheck.Location = new System.Drawing.Point(483, 188);
            this.prioridadcheck.Name = "prioridadcheck";
            this.prioridadcheck.Size = new System.Drawing.Size(67, 17);
            this.prioridadcheck.TabIndex = 5;
            this.prioridadcheck.Text = "Prioridad";
            this.prioridadcheck.UseVisualStyleBackColor = true;
            this.prioridadcheck.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // texNombre
            // 
            this.texNombre.Location = new System.Drawing.Point(202, 63);
            this.texNombre.Name = "texNombre";
            this.texNombre.Size = new System.Drawing.Size(281, 20);
            this.texNombre.TabIndex = 6;
            // 
            // textApellitos
            // 
            this.textApellitos.Location = new System.Drawing.Point(201, 123);
            this.textApellitos.Name = "textApellitos";
            this.textApellitos.Size = new System.Drawing.Size(282, 20);
            this.textApellitos.TabIndex = 7;
            // 
            // textEdad
            // 
            this.textEdad.Location = new System.Drawing.Point(201, 185);
            this.textEdad.Name = "textEdad";
            this.textEdad.Size = new System.Drawing.Size(146, 20);
            this.textEdad.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(568, 313);
            this.Controls.Add(this.textEdad);
            this.Controls.Add(this.textApellitos);
            this.Controls.Add(this.texNombre);
            this.Controls.Add(this.prioridadcheck);
            this.Controls.Add(this.Descencolarbt);
            this.Controls.Add(this.Encolarbt);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.apellidoslb);
            this.Controls.Add(this.nombrelb);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label nombrelb;
        private System.Windows.Forms.Label apellidoslb;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button Encolarbt;
        private System.Windows.Forms.Button Descencolarbt;
        private System.Windows.Forms.CheckBox prioridadcheck;
        private System.Windows.Forms.TextBox texNombre;
        private System.Windows.Forms.TextBox textApellitos;
        private System.Windows.Forms.TextBox textEdad;
    }
}

