using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WindowsFormsApp1
{

    public partial class Form2 : Form
    {
        private Form1 mainForm;
        private readonly string conStr;
        
        public Form2(Form1 form,string conStr)
        {
            InitializeComponent();
            mainForm = form;
            this.conStr=conStr;
        }

        private void creazaButonSec_Click(object sender, EventArgs e)
        {

            string pass = passEdit.Text;
            string user = usernameEdit.Text;
            if (!Validari.validatePass(pass))
            {
                infoEdit.Text = $"EROARE! Parola trebuie sa aibe macar 8 caractere,sa aiba majuscule , numere, si caractere speciale : {@"!@#$%^&*(),.?\:{ }|<>!"}";
                infoEdit.ForeColor = Color.Red;
            }
            
            else if (user == "username" || pass == "password")
            {
                infoEdit.Text = "Nu poti folosi valorile standard! Modifica textul din casute!";
                infoEdit.ForeColor = Color.Red;
            }
            else if (!Validari.validareUser(user)) {
                infoEdit.Text = "Sunt acceptate doar litere mari,mici , si '_' si '.' in username!";
                infoEdit.ForeColor = Color.Red;
                
            }
            else
            {
                using (SqlConnection conn = new SqlConnection(conStr)) {
                    try {
                        string hashedPass = HashPasswords.HashPassword(pass);
                        conn.Open();
                        string sqlCom = "INSERT INTO USERS (Username,PasswordHash) Values (@username,@password)";
                        using (SqlCommand cmd = new SqlCommand(sqlCom, conn))
                        {
                            cmd.Parameters.AddWithValue("@username", user);
                            cmd.Parameters.AddWithValue("@password", hashedPass);
                            cmd.ExecuteNonQuery();

                            mainForm.setInfo("Succes", Color.Green,user);
                            this.Close();
                        }
                    }catch(SqlException ex) when (ex.Number == 2627)
                    {
                        infoEdit.Text = "Usernameul exista deja ,schimba usernameul!";
                    }
                    catch (Exception ex) {
                        infoEdit.Text = "Verificati baza de date si conexiunea la aceasta.Contactati suportul.";
                    }
                }
            }

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void ajutor_Click(object sender, EventArgs e)
        {
            
            MessageBox.Show("Daca doresti sa creezi un cont nou, completeaza campul 'username' si 'password'   apoi click creare. Daca doresti sa editezi un cont,completeaza campul ,new username'(optional) si ,new password'(obligatoriu),apoi click editare.Pentru stergerea unui cont, introduceti un username valid si apasati 'delete'.", "Help.", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void richTextBox1_TextChanged_1(object sender, EventArgs e)
        {

        }
        private void delete_click(object sender, EventArgs e)
        {
            string initUser=usernameEdit.Text;
            if (initUser == "username")
            {

                infoEdit.Text = "Pentru a edita un cont, introdu mai intai usernameul asociat acelui cont! ";

            }else if (!Validari.validareUser(initUser))
            {
                infoEdit.Text = "Eroare! Sunt acceptate doar caractere majuscule si minuscule, '_' si '.' in definirea userului!";
            }
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                string comStr = "Delete From Users where username=@user";
                using (SqlCommand cmd = new SqlCommand(comStr, con))
                {
                    cmd.Parameters.AddWithValue("@user", initUser);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        infoEdit.Text = "Fail! Utilizatorul nu exista";

                    }
                    else
                    {
                        mainForm.setInfoDelete("succes", Color.Green, initUser);
                    }
                }

            }

        }

        private void edit_click(object sender, EventArgs e)
        {
            string initHash=String.Empty;
            string initUser=usernameEdit.Text;
            MessageBox.Show(initUser);
            string  nPass = newPass.Text;
            string nUser = newUser.Text;
            if (!Validari.validareUser(nUser)||!Validari.validareUser(initUser))
            {
                infoEdit.Text = "Eroare! Sunt acceptate doar caractere majuscule si minuscule, '_' si '.' pentru definirea userului!";
            }
            else if(initUser == "username")
            {
                
                infoEdit.Text = "Pentru a edita un cont, introdu mai intai usernameul asociat acelui cont! ";

            }
            else if (!Validari.validatePass(nPass))
            {
                infoEdit.Text = $"Eroare! Parola trebuie sa aiba minim 8 caractere, majuscule,minuscule,numere,si caractere speciale : {@"!@#$%^&*(),.?\\/:{{ }}|<>]\"}";
            }
            
            else if (nPass == "new password")
            {
                infoEdit.Text = "Nu poti folosi valorile standard! Modifica textul din casuta new password!";

            }
            else {
                string hashedNewPass = HashPasswords.HashPassword(nPass);
                using (SqlConnection conn = new SqlConnection(conStr))
                {
                    try
                    {
                        conn.Open();
                        string getCommand = "SELECT Passwordhash From USERS where username=@user";
                        using (SqlCommand cmd = new SqlCommand(getCommand, conn))
                        {
                            cmd.Parameters.AddWithValue("@user", initUser);
                            var interogResult = cmd.ExecuteScalar();
                            if (interogResult == null)
                            {
                                infoEdit.Text = $"Editare esuata! Nu exista contul cu username-ul {initUser} !";
                            }
                            else
                            {
                                initHash = interogResult.ToString();
                                if (HashPasswords.VerifyPassword(nPass, initHash))
                                {
                                    infoEdit.Text = $"Editare esuata! Ai introdus vechea parola pentru utilizatorul selectat!";
                                }
                                else
                                {
                                    string setCommand = "UPDATE USERS SET Passwordhash = @newPassword,username=@nUser WHERE username = @user";
                                    using (SqlCommand updateCmd = new SqlCommand(setCommand, conn))
                                    {
                                        updateCmd.Parameters.AddWithValue("@newPassword", hashedNewPass);
                                        updateCmd.Parameters.AddWithValue("@user", initUser);
                                        if (nUser == "new user")
                                        {
                                            nUser = initUser;
                                            updateCmd.Parameters.AddWithValue("@nUser", initUser);
                                        }
                                        else
                                        {
                                            updateCmd.Parameters.AddWithValue("@nUser", nUser);
                                        }


                                        updateCmd.ExecuteNonQuery();
                                        if (nUser == initUser) mainForm.setInfoEdit("Succes", Color.Green, initUser);
                                        else mainForm.setInfoEdit("Succes", Color.Green, initUser, nUser);
                                        this.Close();
                                    }
                                }
                            }

                        }
                    } catch (Exception ex) {
                        MessageBox.Show(e.ToString());
                    }


                }

            }

        }
    }
}
