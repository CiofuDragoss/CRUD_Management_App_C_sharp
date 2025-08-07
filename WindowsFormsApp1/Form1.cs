using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Mysqlx.Crud;
using System.Text.RegularExpressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private static Form2 instantaf2 = null;
        private readonly string conStr = "Data Source=DRAGOS;Initial Catalog=utilaje;Integrated Security=True;Encrypt=False;";
        public Form1()
        {
            InitializeComponent();
            
        }


        //private 
        private void checkKeys()
        {
            using (SqlConnection connection = new SqlConnection(conStr))
            {
                connection.Open();
                string command = "select Count (*) from keys";
                using (SqlCommand cmd = new SqlCommand(command, connection))
                {
                    int count=(int)cmd.ExecuteScalar();
                    if (count < 3)
                    {
                        MessageBox.Show($"Bun venit in aplicatie! De fiecare data cand introduci un cod root si apesi butonul ,start' pentru a crea si edita conturi,acest cod root va fi criptat si salvat in baza de date.Este o limita predefinita de 3 coduri, si odata ce ai folosit un cod ,acesta nu poate fi modificat sau eliminat din baza de date.Aceste coduri root sunt foarte importante,deoarce doar prin unul din codurile salvate in baza de date,poti accesa dashbordul de editare,creare,si delete conturi.Pana la atingerea limitei, se va salva fiecare cod nou introdus.NOTEAZA CODURILE ROOT INTRODUSE INTR UN loc SIGUR! Mai ai {3-count} sloturi de coduri root disponibile! Format cod root: 000-000", "Ovidius Utilaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

            }

        }
        
        private void TestDatabase()
        {
            try { 
            using (SqlConnection connection = new SqlConnection(conStr))
            {
                try
                {
                    
                    connection.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare,nu ne putem conecta la baza de date! Pentru modificarea conection stringului: variabila 'conStr' din clasa ,form1' " + ex.Message,"eroare");
                    Application.Exit();
                }
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare,nu ne putem conecta la baza de date! Pentru modificarea conection stringului: variabila 'conStr' din clasa ,form1' " + ex.Message,"eroare");
                Application.Exit();
            }

        }
        private Boolean EditCreate( string root)
        {
            
            string pattern = @"^\d{3}-\d{3}$";
            if (!Regex.IsMatch(root,pattern))
            {
                
                infoMain.Text = "Cheia root nu respecta formatul! Format: 000-000";
                infoMain.ForeColor = Color.Red;
                return false;
            }
            bool validRoot = false;
            
                using (SqlConnection connection = new SqlConnection(conStr))
                {
                    connection.Open();
                    string comStr = "SELECT COUNT(*) FROM KEYS";
                    using (SqlCommand command = new SqlCommand(comStr, connection))
                    {
                        bool nuIntrodu = false;
                        int count = (int)command.ExecuteScalar();
                        if (count < 3)
                        {
                            comStr = "SELECT KeyValue FROM KEYS";
                            using (SqlCommand com = new SqlCommand(comStr, connection))
                            {
                                using (SqlDataReader reader = com.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string keyValue = reader["KeyValue"].ToString();
                                        if (HashPasswords.VerifyPassword(root, keyValue))
                                        {
                                            validRoot = true;
                                            nuIntrodu = true;
                                            break;
                                        }
                                    }
                                }





                            }

                            if (!nuIntrodu)
                            {
                                comStr = "INSERT INTO KEYS(KeyValue) VALUES (@KeyValue)";
                                string hashRoot = HashPasswords.HashPassword(root);
                                using (SqlCommand comm = new SqlCommand(comStr, connection))
                                {
                                    comm.Parameters.AddWithValue("@KeyValue", hashRoot);
                                    comm.ExecuteNonQuery();
                                }
                                validRoot = true;
                            }
                        }
                        else
                        {
                            comStr = "SELECT KeyValue FROM KEYS";
                            using (SqlCommand com = new SqlCommand(comStr, connection))
                            {
                                using (SqlDataReader reader = com.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string keyValue = reader["KeyValue"].ToString();
                                        if (HashPasswords.VerifyPassword(root, keyValue))
                                        {
                                            validRoot = true;
                                            break;
                                        }
                                    }
                                }





                            }

                        }
                    }
                }
                if (validRoot)
                {
                    return true;
                }
                else
                {
                    infoMain.Text = "Ai deja toate cheile in baza de date.Cheia root introdusa nu se afla in Baza de date!";
                    infoMain.ForeColor = Color.Red;
                    return false;
                }
            
            
        }
       
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void layoutMain_Paint(object sender, PaintEventArgs e)
        {

        }
        public void setInfoDelete(string info, Color color, string user)
        {
            infoMain.Text = info + $"! Contul cu usernameul {user} a fost sters!";
            infoMain.ForeColor = color;
        }
        public void setInfo(string info,Color color,string user)
        {
            infoMain.Text = info+$"! Contul cu usernameul {user} a fost creat!";
            infoMain.ForeColor = color;
        }
        public void setInfoEdit(string info, Color color, string initUuser,string newUser="")
        {
            if (String.IsNullOrEmpty(newUser))
            {
                infoMain.Text = info + $"! Contului cu usernameul {initUuser} i-a fost modificata parola!";
            }
            else
            {
                infoMain.Text = info + $"! Contului cu usernameul {initUuser} i-a fost modificata parola,si i-a fost atribuit noul username: {newUser} !";
            }
            
            infoMain.ForeColor = color;
        }
        private void login_Click(object sender, EventArgs e)
        {
            string pass = password.Text;
      
            string user = username.Text;
            
            using (SqlConnection con=new SqlConnection(conStr))
            {
                try
                {
                    con.Open();
                    string query = "SELECT passwordHash FROM Users WHERE Username = @Username";
                    using(SqlCommand cmd=new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", user);
                        string passHash = cmd.ExecuteScalar() as string;
                        if (passHash == null)
                        {
                            infoMain.Text="EROARE! Username-ul este gresit sau nu exista!";
                            infoMain.ForeColor = Color.Red;

                        }
                        else
                        {
                            if (HashPasswords.VerifyPassword(pass, passHash)){
                                Form_MainPage main=new Form_MainPage(this,conStr);
                                this.Hide();
                                main.Show();
                            }
                            else
                            {
                                infoMain.Text = "EROARE! Parola incorecta!";
                                infoMain.ForeColor = Color.Red;
                            }
                        }
                    }
                }
                catch(SqlException ex)
                {
                    MessageBox.Show(ex.Message);
                    infoMain.Text=("Eroare la lucrul cu baza de date, verifica ca serverul functioneaza si contacteaza suportul.");
                    infoMain.ForeColor = Color.Red;
                }
            
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void edit_Click(object sender, EventArgs e)
        {
            
            
        }

        private void username_TextChanged(object sender, EventArgs e)
        {


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TestDatabase();
            checkKeys();
        }

        private void start_Click(object sender, EventArgs e)
        {
            string root = rootCod.Text;

            infoMain.Text = "";

            if (EditCreate(root))
            {
                instantaf2 = new Form2(this,conStr);
                instantaf2.ShowDialog();
            }
        }
    }
}
