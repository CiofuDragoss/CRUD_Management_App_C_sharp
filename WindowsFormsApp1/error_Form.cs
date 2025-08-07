using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class error_Form : Form
    {
        private readonly Form_MainPage form;
        public error_Form(Form_MainPage form)
        {
            this.form = form;
            InitializeComponent();
            this.FormClosed += on_Close;
        }
    public void set_Text(string text)
        {
            errorLabel.Text = text;
        }
        public void set_Text_and_Green(string text)
        {
            errorLabel.Text = text;
            errorLabel.ForeColor = Color.Green;
            butonEroare.ForeColor = Color.Green;
        }
        public void on_Close(object sender, EventArgs e)
        {
            errorLabel.ForeColor = Color.Red;
            butonEroare.ForeColor = Color.Red;
        }
        public void on_click(object sender, EventArgs e) 
        {
            this.Close();
        }
    }
}
