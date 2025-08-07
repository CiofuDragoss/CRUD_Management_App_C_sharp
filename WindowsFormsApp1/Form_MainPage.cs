using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlX.XDevAPI.Common;
using WindowsFormsApp1.DataSet1TableAdapters;
using WindowsFormsApp1.DataSet2TableAdapters;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class Form_MainPage : Form
    {
        private string folderImgPath=String.Empty;
        private error_Form error_dialog;
        private Form1 mainForm;
        private int curentIndexUtil=0;
        private readonly string conStr;
        private List<ModelUtilaj> utilaje = new List<ModelUtilaj>();
        private List<ModelInfoInc> listaInfo = new List<ModelInfoInc>();
        private int lenUnitInchiriat;
        string numeSocietate;
        public Form_MainPage(Form1 form,string conStr)
        {
            this.error_dialog=new error_Form(this);
            this.mainForm = form;
            this.conStr = conStr;
            InitializeComponent();
            this.FormClosed += on_Close;
            this.lenUnitInchiriat = 1;
        }
        public void ascundePoza(object sender, EventArgs e)
        {
            pozaUtil.Visible=false;
            pozaUtilLabel.Visible=false;
        }
        
        public void creaza_click(object sender, EventArgs e)
        {
            string nume = numeUtil.Text;
            string stoc = stocUtil.Text;
            string tarif = tarifUtil.Text;
            decimal newTarif = Validari.validateDecimal(tarif);
            int newStoc = Validari.validateTrueInt(stoc);
          if (nume == "denumire exacta")
            {
                
                error_dialog.set_Text("EROARE! Introduceti numele utilajului!");
                error_dialog.ShowDialog();
            }
            else if (nume.Length > 50)
            {
                error_dialog.set_Text("EROARE! Este o limita de 50 de caractere pentru numele utilajului!");
                error_dialog.ShowDialog();
            }
            

        
            else if (newStoc==0 || newTarif==0)
            {
                error_dialog.set_Text("EROARE! In campul stoc trebuie sa introduci un numar intreg(ex. 50) iar in campul tarif trebuie sa introduci un numar intreg sau un numar float( ex. 50.23)");
                error_dialog.ShowDialog();
            }
            else
            {
                using (SqlConnection con=new SqlConnection(conStr))
                {
                    try
                    {
                        con.Open();
                        string command = "INSERT INTO UTILAJE (denumireUtilaj,stocUtilaje,TarifZi) Values(@nume,@stoc,@tarif)";

                        using (SqlCommand cmd = new SqlCommand(command, con))
                        {
                          
                            
                            cmd.Parameters.AddWithValue("@nume",nume);
                            cmd.Parameters.AddWithValue("@stoc", newStoc);
                            cmd.Parameters.AddWithValue("@tarif", newTarif);
                            cmd.ExecuteNonQuery();
                            error_dialog.set_Text_and_Green($"Success! Utilajul cu denumirea {nume} a fost adaugat!");
                            error_dialog.ShowDialog();

                        }
                        cautaNuME.Text = String.Empty;
                        this.uTILAJETableAdapter.Fill(this.dataSet1.UTILAJE);
                    }
                    catch (SqlException ex) {
                        if (ex.Number == 2627 || ex.Number == 2601)
                        {
                            error_dialog.set_Text("EROARE! Acest utilaj exista deja!");
                            error_dialog.ShowDialog();
                        }
                    } catch (Exception ex) {
                        error_dialog.set_Text("EROARE! Probleme la baza de date,verifica conexiunea si contacteaza suportul");
                        error_dialog.ShowDialog();
                    }
                }

            }



        }
        

        public void path_poze(object sender,EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Selectați folderul cu imaginile";
                folderDialog.ShowNewFolderButton = false;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    folderImgPath = folderDialog.SelectedPath;
                    List<string> result = staticHelpers.poze(conStr, folderImgPath);
                    if (result[0] == "OK")
                    {
                        this.uTILAJETableAdapter.Fill(this.dataSet1.UTILAJE);
                        error_dialog.set_Text_and_Green($"Succes! Din totalul de {result[2]} utilaje, ai updatat {result[3]} utilaje cu pozele corespunzatoare denumirii lor. In folder ai un total de {result[1]} poze.Discrepanta dintre totalul de poze dn folder si utilajele updatate cu poze este {int.Parse(result[1])-int.Parse(result[3])}.Daca aceasta nu este 0 , inseamna ca ai poze care nu corespund unui utilaj ,verifica-le!");
                        error_dialog.ShowDialog();
                    }else if (result[0] == "Avertisment")
                    {
                        MessageBox.Show($"Atentie! In folderul tau ai fisiere care NU SUNT POZE.Desi nu este o problema, este recomandat sa le elimini! FISIERELE DE TIP POZA ACCEPTATE SUNT .JPEG,.JPG SI .PNG  !");
                        this.uTILAJETableAdapter.Fill(this.dataSet1.UTILAJE);
                        error_dialog.set_Text_and_Green($"Succes! Din totalul de {result[2]} utilaje, ai updatat {result[3]} utilaje cu pozele corespunzatoare denumirii lor. In folder ai un total de {result[1]} poze.Discrepanta dintre totalul de poze dn folder si utilajele updatate cu poze este {int.Parse(result[1]) - int.Parse(result[3])}.Daca aceasta nu este 0 , inseamna ca ai poze care nu corespund unui utilaj ,verifica-le!");
                        error_dialog.ShowDialog();

                    }else if(result[0] == "eroareImg")
                    {
                        error_dialog.set_Text("Nu ai Imagini in folder! Selecteaza alt folder!");
                        error_dialog.ShowDialog();
                    }
                    else if (result[0] == "eroareUtilU")
                    {
                        error_dialog.set_Text("Pozele din folder nu corespund nici macar unui utilaj! Verifica ce folder ai selectat!");
                        error_dialog.ShowDialog();
                    }
                    else
                    {
                        error_dialog.set_Text("Nu ai utilaje in baza de date! Adauga un utilaj!");
                        error_dialog.ShowDialog();
                    }

                }
            }
        }
        
        public void delete_Util(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0 && dataGridView1.SelectedRows.Count < 2)
                {

                    DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                    int index = Convert.ToInt32(selectedRow.Cells["idUtilaj"].Value);



                    DialogResult result = MessageBox.Show($"Urmeaza sa elimini toate datele legate de utilajul {selectedRow.Cells["Denumire"].Value.ToString().ToUpper()} . ESTI SIGUR? OPERATIUNEA ESTE IREVERSIBILA. ", "Confirmare", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        using (SqlConnection con = new SqlConnection(conStr))
                        {
                            con.Open();
                            string command = "Delete from Utilaje Where idUtilaj=@index";

                            using (SqlCommand com = new SqlCommand(command, con))
                            {

                                com.Parameters.AddWithValue("@index", index);
                                com.ExecuteNonQuery();
                            }
                        }
                        cautaNuME.Text = String.Empty;
                        this.uTILAJETableAdapter.Fill(this.dataSet1.UTILAJE);
                    }


                }
                else
                {
                    error_dialog.set_Text("EROARE! Selecteaza un rand.Daca ai selectat mai multe randuri , trebuie sa alegi doar unul pentru a continua!");
                    error_dialog.ShowDialog();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number== 547)
                {
                    error_dialog.set_Text("EROARE! Acest utilaj este inregistrat intr-o inchiriere activa !");
                    error_dialog.ShowDialog();
                }
            }

        }


        public void modifica_stoc(object sender, EventArgs e)
        {
            
            string val = valStocDel.Text;
            int valint = Validari.validateTrueInt(val);
            if (valint==0)
            {
                error_dialog.set_Text("Eroare! Introdu o o valoare mai mare de 0 care nu este negativa in casuta valore!");
                error_dialog.ShowDialog();
            }
            else if (dataGridView1.SelectedRows.Count > 0 && dataGridView1.SelectedRows.Count < 2)
            {
                
                    DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                    int index = Convert.ToInt32(selectedRow.Cells["idUtilaj"].Value);
                DataRow[] foundRows = dataSet1.Tables[0].Select($"idUtilaj = {index}");
                int stocCurent = Convert.ToInt32(foundRows[0]["Stoc"]);
                System.Windows.Forms.Button clickedButton = (System.Windows.Forms.Button)sender;
                string nume = clickedButton.Name;
                int stocNou = 0;
                if (nume == "adaugaStoc")
                {
                    stocNou = stocCurent + valint;
                }
                else
                {
                    stocNou = stocCurent - valint;
                }
                if (stocNou < 0)
                {
                    error_dialog.set_Text($"EROARE! STOC NEGATIV. Incerci sa elimini valoarea {valint} din stocul curent {stocCurent}");
                    error_dialog.ShowDialog();
                }

                else
                {
                    DialogResult result = MessageBox.Show($"Urmeaza sa scazi valoarea de {valint} de la stocul curent al utilajului {selectedRow.Cells["Denumire"].Value.ToString().ToUpper()} rezultand noul stoc de {stocNou}. ESTI SIGUR CA VREI SA CONTINUI?", "Confirmare", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        using (SqlConnection con = new SqlConnection(conStr))
                        {
                            con.Open();
                            string command = "UPDATE UTILAJE SET stocUtilaje=@valoareStocNou Where idUtilaj=@index";

                            using (SqlCommand com = new SqlCommand(command, con))
                            {
                                com.Parameters.AddWithValue("@valoareStocNou", stocNou);
                                com.Parameters.AddWithValue("@index", index);
                                com.ExecuteNonQuery();
                            }
                        }
                        cautaNuME.Text = String.Empty;
                        this.uTILAJETableAdapter.Fill(this.dataSet1.UTILAJE);
                    }
                }

            }
            else
            {
                error_dialog.set_Text("EROARE! Selecteaza un rand.Daca ai selectat mai multe randuri , trebuie sa alegi doar unul pentru a continua!");
                error_dialog.ShowDialog();
            }
                
                

                }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            
                if (dataGridView1.SelectedRows.Count == 1)
                {
                    
                    string imagePath = dataGridView1.SelectedRows[0].Cells["spImagine"].Value.ToString();
                    

                    if (File.Exists(imagePath))
                    {
                        pozaUtilLabel.Visible = true;
                        pozaUtil.Image = Image.FromFile(imagePath);
                        pozaUtil.Visible = true;
                    }
                    else
                    {
                        pozaUtilLabel.Visible = false;
                        pozaUtil.Visible = false;
                    }
                }
                else
                {
                    pozaUtilLabel.Visible = false;
                    pozaUtil.Visible = false;
                }
            }
            
            
            
        

        public void filtru_utilaje(object sender,EventArgs e)
        {
            string filter = "denumire LIKE '%" + cautaNuME.Text + "%'";
            uTILAJEBindingSource.Filter = filter;
        }
        public void filtru_incNume(object sender, EventArgs e)
        {
            string filter = "denumireSocietate LIKE '%" + cautaInc.Text + "%'";
            afisareIncBindingSource.Filter = filter;
        }
        

        public void refresh(object sender, EventArgs e)
        {
                cautaNuME.Text = String.Empty;
                this.uTILAJETableAdapter.Fill(this.dataSet1.UTILAJE);
                
        }
        

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "stoc" && e.Value != null)
            {
                if (e.Value.ToString() == "0")
                {
                    e.Value = "out of stock";
                }
                else
                {
                    e.Value = $"{e.Value} unitati";
                }
                e.FormattingApplied = true;
            }
            else if (dataGridView1.Columns[e.ColumnIndex].Name == "tarif_zi" && e.Value != null)
            {
                e.Value = $"{e.Value} ron"; 
                e.FormattingApplied = true;
            }
        }
        public void disable_Combo(object sender, EventArgs e)
        {
            if (societateNoua.Text != "")
            {
                societateExistenta.SelectedIndex = -1;
                societateExistenta.Enabled = false;
            }
            else
            {
                societateExistenta.Enabled = true;
            }
        }

        
        public void click_startInchiriere(object sender, EventArgs e)
        {
            string societate =societateNoua.Text;

            if (societateExistenta.SelectedItem != null)
            {

                if (!Validari.validatePicker(dataInchiriere))
                {
                    error_dialog.set_Text("EROARE! Data selectata este mai veche decat data curenta! Modifica campul data inchiriere.");
                    error_dialog.ShowDialog();
                }
                else if (!Validari.validateSelected(dataGridView1))
                {
                    error_dialog.set_Text("EROARE! Selecteaza macar un utilaj ( tot randul ) din tabelul date utilaje. Apasa butonul help din management inchirieri pentru mai multe informatii.");
                    error_dialog.ShowDialog();
                }
                else
                {

                    reloadInc.Enabled = false;
                    reloadUtil.Enabled = false;
                    layoutUtil.Enabled = false;
                    layoutInc.Enabled = false;
                    logOut.Enabled = false;
                    dataGridView1.Enabled = false;
                    dataGridView2.Enabled = false;
                    layoutCinc.Visible = true;
                }

            }
            else {
            if (!Validari.validareSocietate(societate))
                {
                    error_dialog.set_Text("EROARE! Pentru denumirea societatii poti folosi minuscule,majuscule, numere, si '.' !");
                    error_dialog.ShowDialog();
                }
                else if (String.IsNullOrEmpty(societate))
                {
                    error_dialog.set_Text("EROARE! Trebuie sa introduci numele unei noi societati comerciale sau sa selectezi una existenta!");
                    error_dialog.ShowDialog();
                }
                else if (!Validari.validatePicker(dataInchiriere))
                {
                    error_dialog.set_Text("EROARE! Data selectata este mai veche decat data curenta! Modifica campul data inchiriere.");
                    error_dialog.ShowDialog();
                } else if (!Validari.validateSelected(dataGridView1))
                {
                    error_dialog.set_Text("EROARE! Selecteaza macar un utilaj ( tot randul ) din tabelul date utilaje. Apasa butonul help din management inchirieri pentru mai multe informatii.");
                    error_dialog.ShowDialog();
                }
                else
                {
                    reloadInc.Enabled = false;
                    reloadUtil.Enabled = false;
                    layoutUtil.Enabled = false;
                    layoutInc.Enabled = false;
                    logOut.Enabled = false;
                    dataGridView1.Enabled = false;
                    dataGridView2.Enabled = false;
                    layoutCinc.Visible = true;
                }
            }


        }

        public void on_LoadInchirieriInfo(object sender, EventArgs e)
        {
            if ((sender as Control).Visible)
            {
                utilaje = staticHelpers.getSelectedUtils(dataGridView1, dataSet1);
                DateTime data = dataInchiriere.Value;
                panaPe.ValueChanged -= DATE_CHANGED_stoc;
                panaPe.Value = data.AddDays(1);
                panaPe.ValueChanged += DATE_CHANGED_stoc;
                if (societateExistenta.SelectedItem != null)
                {
                    numeSocietate = societateExistenta.Text;
                    staticHelpers.setTextLabelMain(labelInfoInc, societateExistenta.Text, utilaje.Count, data);
                }
                else
                {
                    numeSocietate = societateNoua.Text;
                    staticHelpers.setTextLabelMain(labelInfoInc, societateNoua.Text, utilaje.Count, data);
                }
                staticHelpers.initializeLabelSec(labelUpdatingInc, utilaje[0]);
            }
            MessageBox.Show($"ASta este lungimea listei de utilaje selectate: "+ utilaje.Count);

        }
        public void  on_click_renunta(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show($" Esti sigur ca vrei sa renunti la aceasta inchiriere?", "Confirmare", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                societateNoua.Text = "";
                unitatiDeInchiriat.Text = "";
                reloadInc.Enabled = true;
                reloadUtil.Enabled = true;
                layoutUtil.Enabled = true;
                layoutInc.Enabled = true;
                logOut.Enabled = true;
                dataGridView1.Enabled = true;
                dataGridView2.Enabled = true;
                layoutCinc.Visible = false;
                listaInfo.Clear();
            }
        }
        public void text_CHANGED_stoc(object sender, EventArgs e)
        {
            ModelUtilaj currentUtil = utilaje[curentIndexUtil];

            if (!String.IsNullOrEmpty(unitatiDeInchiriat.Text))
            {
                if (Validari.validateTrueInt(unitatiDeInchiriat.Text) == 0)
                {

                    error_dialog.set_Text("EROARE! Valoarea introdusa in campul nr unitati trebuie sa fie un numar intreg mai mare decat 0!");
                    error_dialog.ShowDialog();
                    unitatiDeInchiriat.Text = "";
                }
                else if (currentUtil.Stoc < int.Parse(unitatiDeInchiriat.Text))
                {
                    error_dialog.set_Text("EROARE! UNITATILE de inchiriat trebuie sa aibe o valoare mai mica sau egala cu stocul curent al utilajului!");
                    error_dialog.ShowDialog();
                    unitatiDeInchiriat.Text = "";
                }
                else
                {

                    int nrZile = (panaPe.Value - dataInchiriere.Value).Days + 1;
                    decimal totalDePlata = currentUtil.TarifZi * nrZile * int.Parse(unitatiDeInchiriat.Text);
                    staticHelpers.updateLabelSec(labelUpdatingInc, currentUtil, nrZile, totalDePlata);


                }
            }
        }


            public void DATE_CHANGED_stoc(object sender, EventArgs e)
        
        
        {
            if (panaPe.Value <= dataInchiriere.Value)
            {
                error_dialog.set_Text("EROARE! Data selectata trebuie sa fie mai mare decat data selectata pentru creerea inchirierii!");
                error_dialog.ShowDialog();
                DateTime data = dataInchiriere.Value;
                
                panaPe.Value = data.AddDays(1);
                
            }
            else
            {
                ModelUtilaj currentUtil = utilaje[curentIndexUtil];
                int nrZile = (panaPe.Value - dataInchiriere.Value).Days+1;
                if(String.IsNullOrEmpty(unitatiDeInchiriat.Text))
                staticHelpers.updateLabelSec(labelUpdatingInc, currentUtil, nrZile,0 );
                else
                {
                    decimal totalDePlata = currentUtil.TarifZi*nrZile*int.Parse(unitatiDeInchiriat.Text); 
                    staticHelpers.updateLabelSec(labelUpdatingInc, currentUtil, nrZile, totalDePlata);
                }

            }
        }

        public void on_clickConfirm(object sender, EventArgs e)
        {
            bool exceptie = false;
            int indexSocietate = -1;
            int indexInc = -1;
            if (String.IsNullOrEmpty(unitatiDeInchiriat.Text))
            {
                error_dialog.set_Text("Eroare! Completeaza unitatile de inchiriat pentru utilajul curent!");
                error_dialog.ShowDialog();
            }
            else if (utilaje.Count > listaInfo.Count + 1)
            {
                error_dialog.set_Text($"Eroare! Ai selectat {utilaje.Count} utilaje de inchiriat, insa nu ai completat datele pentru fiecare!");
                error_dialog.ShowDialog();
            }
            else
            {

                DialogResult result = MessageBox.Show($"Doresti sa confirmi si sa inregistrezi datele inchirierii? Ai completat date pentru {utilaje.Count} utilaje.", "Confirmare", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        ModelUtilaj util = utilaje[utilaje.Count - 1];
                        staticHelpers.addToListInfo(listaInfo, util.IdUtil, (panaPe.Value - dataInchiriere.Value).Days + 1, util.TarifZi, int.Parse(unitatiDeInchiriat.Text));
                        indexSocietate = staticHelpers.getSocietateIndex(conStr, societateExistenta, societateNoua);
                        indexInc = staticHelpers.createInchiriere(conStr, indexSocietate, dataInchiriere.Value,listaInfo);
                    
                    }
                    catch(SqlException ex)
                    {
                        exceptie = true;
                        societateNoua.Text = "";
                        reloadInc.Enabled = true;
                        reloadUtil.Enabled = true;
                        layoutUtil.Enabled = true;
                        layoutInc.Enabled = true;
                        logOut.Enabled = true;
                        dataGridView1.Enabled = true;
                        dataGridView2.Enabled = true;
                        layoutCinc.Visible = false;
                        listaInfo.Clear();
                        error_dialog.set_Text("Eroare! Ai introdus o societate existenta in campul societate noua! Reia procesul de la capat selectand societatea introdusa!");
                        error_dialog.ShowDialog();
                    }

                    if (!exceptie)
                    {
                        staticHelpers.createContinut(conStr, listaInfo, utilaje, indexInc);
                        unitatiDeInchiriat.Text = "";
                        reloadInc.Enabled = true;
                        reloadUtil.Enabled = true;
                        layoutUtil.Enabled = true;
                        layoutInc.Enabled = true;
                        logOut.Enabled = true;
                        dataGridView1.Enabled = true;
                        dataGridView2.Enabled = true;
                        layoutCinc.Visible = false;
                        dataGridView3.DataSource = null;
                        dataGridView3.Visible = false;
                        this.afisareIncTableAdapter.Fill(this.dataSet2.AfisareInc);
                        this.inchirieriTableAdapter.Fill(this.dataSet2.Inchirieri);
                        this.societatiComercialeTableAdapter.Fill(this.dataSet2.SocietatiComerciale);
                        i_continutTableAdapter adapter = new i_continutTableAdapter();
                        adapter.Fill(this.dataSet2.i_continut);
                        DataSet2TableAdapters.UTILAJETableAdapter adapteruTIL = new DataSet2TableAdapters.UTILAJETableAdapter();
                        adapteruTIL.Fill(this.dataSet2.UTILAJE);
                        this.uTILAJETableAdapter.Fill(this.dataSet1.UTILAJE);
                        listaInfo.Clear();
                        error_dialog.set_Text_and_Green($"Succes! Ai inregistrat pentru societatea comerciala {numeSocietate} inchirierea a {utilaje.Count} categorii de utilaje. Daca doresti sa vezi detaliile clare, click in tabelul de inchirieri pe noua inchiriere creata! ");
                        error_dialog.ShowDialog();
                    }

                }


            }
        }

        public void on_clickNext(object sender, EventArgs e)
        { 
            ModelUtilaj prevutil = utilaje[curentIndexUtil];
            if (String.IsNullOrEmpty(unitatiDeInchiriat.Text))
            {
                error_dialog.set_Text("Eroare! Nu poti continua fara sa adaugi numarul unitatilor de inchiriat!");
                error_dialog.ShowDialog();
            }
            else
            {
                if (curentIndexUtil < utilaje.Count-1)
                {
                    staticHelpers.addToListInfo(listaInfo,prevutil.IdUtil, (panaPe.Value - dataInchiriere.Value).Days + 1, prevutil.TarifZi, int.Parse(unitatiDeInchiriat.Text));
                    curentIndexUtil += 1;

                    unitatiDeInchiriat.Text = "";



                    DateTime data = dataInchiriere.Value;
                    if (societateExistenta.SelectedItem != null)
                        staticHelpers.setTextLabelMain(labelInfoInc, societateExistenta.Text, utilaje.Count, data);
                    else
                        staticHelpers.setTextLabelMain(labelInfoInc, societateNoua.Text, utilaje.Count, data);
                    staticHelpers.initializeLabelSec(labelUpdatingInc, utilaje[curentIndexUtil]);

                }
                
            }
            MessageBox.Show($"Lungimea listei modelInfo este" + listaInfo.Count);
            
            
            
        }

        
        public void onClickBackInfo(object sender, EventArgs e)
        {
            if (curentIndexUtil > 0)
            {
                curentIndexUtil -= 1;
                unitatiDeInchiriat.Text = "";
                staticHelpers.removeFromListInfo(listaInfo);


                DateTime data = dataInchiriere.Value;
                if (societateExistenta.SelectedItem != null)
                    staticHelpers.setTextLabelMain(labelInfoInc, societateExistenta.Text, utilaje.Count, data);
                else
                    staticHelpers.setTextLabelMain(labelInfoInc, societateNoua.Text, utilaje.Count, data);
                staticHelpers.initializeLabelSec(labelUpdatingInc, utilaje[curentIndexUtil]);
                
            }
            
                    

        }

        public void onClickRenunta(object sender, EventArgs e)
        
        {

        }

        public void click_logOut(object sender, EventArgs e)
        {
            this.Close();
            mainForm.Show();
        }
        public void on_Close(object sender, EventArgs e)
        {
            mainForm.Show();
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void richTextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void richTextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void richTextBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form_MainPage_Load(object sender, EventArgs e)
        {
           
            this.afisareIncTableAdapter.Fill(this.dataSet2.AfisareInc);
            this.inchirieriTableAdapter.Fill(this.dataSet2.Inchirieri);
            
            this.societatiComercialeTableAdapter.Fill(this.dataSet2.SocietatiComerciale);

            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            this.uTILAJETableAdapter.Fill(this.dataSet1.UTILAJE);
            i_continutTableAdapter adapter = new i_continutTableAdapter();
            adapter.Fill(this.dataSet2.i_continut);
            DataSet2TableAdapters.UTILAJETableAdapter adapteruTIL = new DataSet2TableAdapters.UTILAJETableAdapter();
            adapteruTIL.Fill(this.dataSet2.UTILAJE);


        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox10_TextChanged(object sender, EventArgs e)
        {

        }
       
        private void button16_Click(object sender, EventArgs e)
        {

        }

        private void button17_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void onDoubleClickGrid(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row= dataGridView2.Rows[e.RowIndex];
                int idInchiriere = (int)row.Cells["idInc"].Value;
                DataTable dtIContinut = dataSet2.Tables["i_continut"];
                DataTable dtUtilaje = dataSet2.Tables["UTILAJE"];
                

                DataTable resultTable = dtIContinut.Clone();
                resultTable.Columns.Add("Utilaj", typeof(string));
               
                var query = from continut in dtIContinut.AsEnumerable()
                            join utilaj in dtUtilaje.AsEnumerable()
                            on continut.Field<int>("IdUtilaj") equals utilaj.Field<int>("idUtilaj")
                            where continut.Field<int>("idInchiriere") == idInchiriere
                            select new
                            {
                                
                                rowContinut = continut,
                                denumire = utilaj.Field<string>("denumireUtilaj")

                            };
                foreach (var item in query)
                {
                    DataRow newRow = resultTable.NewRow();


                    newRow.ItemArray = item.rowContinut.ItemArray;


                    newRow["Utilaj"] = item.denumire;


                    resultTable.Rows.Add(newRow);
                }
                
                dataGridView3.DataSource = resultTable;
                dataGridView3.Visible = true;
            }
        }
        private void clickBack(object sender, EventArgs e)
        {
            dataGridView3.DataSource = null;
            dataGridView3.Visible = false;
        }
        private void reload_inchirieri(object sender, EventArgs e)
        {
            cautaInc.Text = "";
            dataGridView3.DataSource = null;
            dataGridView3.Visible = false;
            this.afisareIncTableAdapter.Fill(this.dataSet2.AfisareInc);
            this.inchirieriTableAdapter.Fill(this.dataSet2.Inchirieri);
            this.societatiComercialeTableAdapter.Fill(this.dataSet2.SocietatiComerciale);
            i_continutTableAdapter adapter = new i_continutTableAdapter();
            adapter.Fill(this.dataSet2.i_continut);
            DataSet2TableAdapters.UTILAJETableAdapter adapteruTIL = new DataSet2TableAdapters.UTILAJETableAdapter();
            adapteruTIL.Fill(this.dataSet2.UTILAJE);
        }

        private void pozaUtil_Click(object sender, EventArgs e)
        {

        }
    }
}
