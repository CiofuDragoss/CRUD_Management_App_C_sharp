using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using System.Data;
using Mysqlx.Crud;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    internal class staticHelpers
    {
        public static void removeFromListInfo(List<ModelInfoInc> listaInc)
        {
            listaInc.RemoveAt(listaInc.Count - 1);
        }

        public static int getSocietateIndex(string conStr,System.Windows.Forms.ComboBox box,RichTextBox textBox)
        {
            int index = -1;
            if (box.SelectedValue != null)
            {
                index = (int)box.SelectedValue;
            }
            else {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();
                    string numeSocietate = textBox.Text;
                    string command = "INSERT INTO SocietatiComerciale(denumireSocietate)    OUTPUT INSERTED.idSocietate VALUES(@numeSocietate)";
                    using (SqlCommand cmd = new SqlCommand(command, con))
                    {
                        cmd.Parameters.AddWithValue("@numeSocietate", numeSocietate);
                        index = (int)cmd.ExecuteScalar();

                    }



                }
            }
            return index;
        }
        public static DataTable GetInfoInc(DataSet dataSet,int idInc)
        {
            DataTable dtIContinut = dataSet.Tables["i_continut"];
            DataTable dtUtilaje = dataSet.Tables["utilaje"];
            

            DataTable resultTable = dtIContinut.Clone();
            resultTable.Columns.Add("Utilaj", typeof(string));

            var query = from continut in dtIContinut.AsEnumerable()
                        join utilaj in dtUtilaje.AsEnumerable()
                        on continut.Field<int>("IdUtilaj") equals utilaj.Field<int>("idUtilaj")
                        where continut.Field<int>("idInchiriere") == idInc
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
            return resultTable;

        }
        public static int createInchiriere(string conStr,int societateId,DateTime data,List<ModelInfoInc> listaModel)
        {
            int index = 0;
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                decimal total = getTotal(listaModel);
                string command = "INSERT INTO Inchirieri(dataImprumut,idSocietate,total)    OUTPUT INSERTED.idInchiriere VALUES(@data,@idSoc,@total)";
                using (SqlCommand cmd = new SqlCommand(command, con))
                {
                    cmd.Parameters.AddWithValue("@data", data);
                    cmd.Parameters.AddWithValue("@idSoc", societateId);
                    cmd.Parameters.AddWithValue("@total",total);
                    index = (int)cmd.ExecuteScalar();

                }



            }
            return index;
        }
        public static decimal getTotal(List<ModelInfoInc> listaInfo)
        {
            decimal result = 0;
            foreach(ModelInfoInc info in listaInfo)
            {
                result += info.total;
            }
            return result;
        }
        public static void createContinut(string conStr,List<ModelInfoInc> listaInfo,List<ModelUtilaj> listaUtil,int idINC)
        {
            using (SqlConnection con = new SqlConnection(conStr)) 
            {

                con.Open();
                string command="INSERT INTO I_CONTINUT(IDINCHIRIERE,IdUtilaj,NrZile,TarifZi,total,Nr_Unit) Values(@idInc,@idUtilaj,@NrZile,@TarifZi,@total,@Nr_unit)";
                int i = 0;
                foreach (ModelInfoInc info in listaInfo)
                {
                   
                    string command_util = "Update Utilaje Set stocUtilaje=@newStoc Where idUtilaj=@id";
                    using (SqlCommand cmdd = new SqlCommand(command_util, con))
                    {
                        cmdd.Parameters.AddWithValue("@newStoc", listaUtil[i].Stoc - info.stoc);
                        cmdd.Parameters.AddWithValue("@id",info.IdUtilaj);
                        cmdd.ExecuteNonQuery();
                    }
                    i += 1;
                    using (SqlCommand cmd = new SqlCommand(command, con))
                    {
                        cmd.Parameters.AddWithValue("@idInc", idINC);
                        cmd.Parameters.AddWithValue("@idUtilaj", info.IdUtilaj);
                        cmd.Parameters.AddWithValue("@NrZile", info.nrZile);
                        cmd.Parameters.AddWithValue("@TarifZi", info.TarifZi);
                        cmd.Parameters.AddWithValue("@total",info.total);
                        cmd.Parameters.AddWithValue("@Nr_unit", info.stoc);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
        public static void addToListInfo(List<ModelInfoInc> listaInc, int idUtilaj, int nrZile, decimal tarifZi, int stoc) 
        {
                listaInc.Add(new ModelInfoInc(idUtilaj, nrZile, tarifZi,stoc));
        }
        public static void setTextLabelMain(Label label,string societate,int count,DateTime data)
        {
            label.ForeColor = System.Drawing.Color.Blue;
            label.Text = $"Inchiriere pentru {societate},pentru {count} tipuri de utilaje in data de {data.ToString("dd-MM-yyyy")}.";
        }
        public static void initializeLabelSec(Label label,ModelUtilaj utilaj) 
        {
            label.Text = $"Utilajul pentru care trebuie introduse date este [{utilaj.Denumire}] Tariful pe zi este {utilaj.TarifZi} iar stocul curent este {utilaj.Stoc}. ";
        }
        public static void updateLabelSec(Label label, ModelUtilaj utilaj,int nrZile,decimal total)
        {
            label.Text = $"Utilajul  este [{utilaj.Denumire}].Se va inchiria pe o perioada de {nrZile} zile.Tariful pe zi este {utilaj.TarifZi} iar totalul de plata este {total} lei.Daca datele sunt CORECTE continuati catre urmatoare categorie de utilaj selectata ";
        }
         
        public static List<ModelUtilaj> getSelectedUtils(DataGridView grid, DataSet dataSet)
        {
            DataTable utilajeTable = dataSet.Tables["UTILAJE"];
            List<ModelUtilaj> selectedItems = new List<ModelUtilaj>();
            foreach (DataGridViewRow row in grid.SelectedRows)
            {
                int idUtil = Convert.ToInt32(row.Cells["idUtilaj"].Value);
                DataRow[] rand = utilajeTable.Select($"idUtilaj = {idUtil}");
                DataRow foundRow = rand[0];
                ///(SELECT     idUtilaj, denumireUtilaj AS denumire, stocUtilaje AS Stoc, TarifZi AS Tarif_zi, spImagine
                ModelUtilaj utilaj = new ModelUtilaj(foundRow["denumire"].ToString(), Convert.ToInt32(foundRow["IdUtilaj"]), Convert.ToDecimal(foundRow["Tarif_zi"]), Convert.ToInt32(foundRow["Stoc"]));
                selectedItems.Add(utilaj);
            }
            return selectedItems;
        }
        

        public static List<string> poze(string conStr, string path)
        {
            List<string> result = new List<string>();
            result.Add("OK");
            List<string> pathsAll = new List<string>();
            pathsAll = Directory.GetFiles(path, "*.*").ToList();
            int lenPathsAll = pathsAll.Count;
            List<string> pathsImg = pathsAll.Where(file => file.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
            file.EndsWith(".png", StringComparison.OrdinalIgnoreCase)||
            file.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)).ToList();

            if (lenPathsAll > pathsImg.Count)
            {
                result[0] = "Avertisment";
            }
            if (pathsImg.Count == 0)
            {
                result[0] = "eroareImg";
                return result;
            }

            result.Add(pathsImg.Count.ToString());
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                int nrUtilaje = 0;
                int countUtilajeUpdatate = 0;
                conn.Open();
                using (SqlCommand cmdd = new SqlCommand("Select Count(*) From utilaje", conn))
                {
                    nrUtilaje = (int)cmdd.ExecuteScalar();
                    result.Add(nrUtilaje.ToString());
                }
                if (nrUtilaje > 0)
                {
                    foreach (string imgPath in pathsImg)
                    {
                        string fileName = Path.GetFileNameWithoutExtension(imgPath);
                        string query = "Update Utilaje Set spImagine =@imgPath Where denumireUtilaj=@nume";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("imgPath", imgPath);
                            cmd.Parameters.AddWithValue("nume", fileName);
                            int updated = cmd.ExecuteNonQuery();
                            if (updated == 1)
                            {
                                countUtilajeUpdatate++;
                            }
                        }
                    }
                    if (countUtilajeUpdatate == 0)
                    {
                        result[0] = "eroareUtilU";
                        return result;
                    }
                    result.Add(countUtilajeUpdatate.ToString());
                }
                else
                {
                    result[0] = "eroareUtil";
                    return result;
                }
            }

            return result;
        }
    }
}


