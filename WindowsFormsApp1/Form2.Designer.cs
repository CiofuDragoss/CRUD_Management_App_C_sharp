namespace WindowsFormsApp1
{
    partial class Form2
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.newPass = new System.Windows.Forms.RichTextBox();
            this.newUser = new System.Windows.Forms.RichTextBox();
            this.usernameEdit = new System.Windows.Forms.RichTextBox();
            this.passEdit = new System.Windows.Forms.RichTextBox();
            this.infoEdit = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.ButonEditare = new System.Windows.Forms.Button();
            this.creazaButonSec = new System.Windows.Forms.Button();
            this.ajutor = new System.Windows.Forms.Button();
            this.delete = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.newPass, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.newUser, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.usernameEdit, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.passEdit, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.flowLayoutPanel1, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.infoEdit, 0, 5);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 7;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(369, 246);
            this.tableLayoutPanel1.TabIndex = 0;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // newPass
            // 
            this.newPass.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.newPass.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newPass.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.newPass.Location = new System.Drawing.Point(108, 91);
            this.newPass.Name = "newPass";
            this.newPass.Size = new System.Drawing.Size(153, 22);
            this.newPass.TabIndex = 5;
            this.newPass.Text = "new password";
            // 
            // newUser
            // 
            this.newUser.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.newUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newUser.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.newUser.Location = new System.Drawing.Point(108, 63);
            this.newUser.Name = "newUser";
            this.newUser.Size = new System.Drawing.Size(153, 22);
            this.newUser.TabIndex = 3;
            this.newUser.Text = "new user";
            this.newUser.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged_1);
            // 
            // usernameEdit
            // 
            this.usernameEdit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.usernameEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernameEdit.Location = new System.Drawing.Point(135, 3);
            this.usernameEdit.Name = "usernameEdit";
            this.usernameEdit.Size = new System.Drawing.Size(98, 26);
            this.usernameEdit.TabIndex = 2;
            this.usernameEdit.Text = "username";
            this.usernameEdit.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // passEdit
            // 
            this.passEdit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.passEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passEdit.Location = new System.Drawing.Point(135, 35);
            this.passEdit.Name = "passEdit";
            this.passEdit.Size = new System.Drawing.Size(98, 22);
            this.passEdit.TabIndex = 1;
            this.passEdit.Text = "password";
            // 
            // infoEdit
            // 
            this.infoEdit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.infoEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.infoEdit.ForeColor = System.Drawing.Color.Red;
            this.infoEdit.Location = new System.Drawing.Point(28, 158);
            this.infoEdit.Name = "infoEdit";
            this.infoEdit.Size = new System.Drawing.Size(312, 58);
            this.infoEdit.TabIndex = 4;
            this.infoEdit.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.flowLayoutPanel1.Controls.Add(this.delete);
            this.flowLayoutPanel1.Controls.Add(this.ButonEditare);
            this.flowLayoutPanel1.Controls.Add(this.creazaButonSec);
            this.flowLayoutPanel1.Controls.Add(this.ajutor);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(17, 119);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(335, 35);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // ButonEditare
            // 
            this.ButonEditare.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ButonEditare.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButonEditare.Location = new System.Drawing.Point(85, 3);
            this.ButonEditare.Name = "ButonEditare";
            this.ButonEditare.Size = new System.Drawing.Size(76, 28);
            this.ButonEditare.TabIndex = 1;
            this.ButonEditare.Text = "Editare";
            this.ButonEditare.UseVisualStyleBackColor = false;
            this.ButonEditare.Click += new System.EventHandler(this.edit_click);
            // 
            // creazaButonSec
            // 
            this.creazaButonSec.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.creazaButonSec.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.creazaButonSec.Location = new System.Drawing.Point(167, 3);
            this.creazaButonSec.Name = "creazaButonSec";
            this.creazaButonSec.Size = new System.Drawing.Size(76, 28);
            this.creazaButonSec.TabIndex = 0;
            this.creazaButonSec.Text = "Creeaza";
            this.creazaButonSec.UseVisualStyleBackColor = false;
            this.creazaButonSec.Click += new System.EventHandler(this.creazaButonSec_Click);
            // 
            // ajutor
            // 
            this.ajutor.BackColor = System.Drawing.Color.LightCoral;
            this.ajutor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ajutor.Location = new System.Drawing.Point(249, 3);
            this.ajutor.Name = "ajutor";
            this.ajutor.Size = new System.Drawing.Size(76, 28);
            this.ajutor.TabIndex = 2;
            this.ajutor.Text = "help?";
            this.ajutor.UseVisualStyleBackColor = false;
            this.ajutor.Click += new System.EventHandler(this.ajutor_Click);
            // 
            // delete
            // 
            this.delete.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delete.Location = new System.Drawing.Point(3, 3);
            this.delete.Name = "delete";
            this.delete.Size = new System.Drawing.Size(76, 28);
            this.delete.TabIndex = 3;
            this.delete.Text = "Delete";
            this.delete.UseVisualStyleBackColor = false;
            this.delete.Click += new System.EventHandler(this.delete_click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(369, 246);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button creazaButonSec;
        private System.Windows.Forms.Button ButonEditare;
        private System.Windows.Forms.RichTextBox usernameEdit;
        private System.Windows.Forms.RichTextBox passEdit;
        private System.Windows.Forms.Button ajutor;
        private System.Windows.Forms.RichTextBox newUser;
        private System.Windows.Forms.RichTextBox newPass;
        private System.Windows.Forms.Button delete;
        private System.Windows.Forms.Label infoEdit;
    }
}