namespace ProcesadorJSON_API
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
            lblEstado = new Label();
            btnCargarJSON = new Button();
            txtJSONCrudo = new TextBox();
            dgvUsuarios = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(71, 542);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(27, 20);
            lblEstado.TabIndex = 0;
            lblEstado.Text = "---";
            // 
            // btnCargarJSON
            // 
            btnCargarJSON.Location = new Point(512, 542);
            btnCargarJSON.Name = "btnCargarJSON";
            btnCargarJSON.Size = new Size(187, 29);
            btnCargarJSON.TabIndex = 1;
            btnCargarJSON.Text = "Simular Peticion";
            btnCargarJSON.UseVisualStyleBackColor = true;
            btnCargarJSON.Click += btnCargarJSON_Click;
            // 
            // txtJSONCrudo
            // 
            txtJSONCrudo.Location = new Point(22, 23);
            txtJSONCrudo.Multiline = true;
            txtJSONCrudo.Name = "txtJSONCrudo";
            txtJSONCrudo.ScrollBars = ScrollBars.Vertical;
            txtJSONCrudo.Size = new Size(539, 460);
            txtJSONCrudo.TabIndex = 2;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new Point(606, 23);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.RowHeadersWidth = 51;
            dgvUsuarios.Size = new Size(390, 399);
            dgvUsuarios.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LimeGreen;
            ClientSize = new Size(1057, 680);
            Controls.Add(dgvUsuarios);
            Controls.Add(txtJSONCrudo);
            Controls.Add(btnCargarJSON);
            Controls.Add(lblEstado);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEstado;
        private Button btnCargarJSON;
        private TextBox txtJSONCrudo;
        private DataGridView dgvUsuarios;
    }
}
