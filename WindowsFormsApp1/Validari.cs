using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace WindowsFormsApp1
{
    internal class Validari
    {

        public static bool validatePicker(DateTimePicker picker)
        {
            if (picker.Value.Date< DateTime.Now.Date)
            {
                return false;
            }
            return true;
        }
        public static bool validateUtilaj(string utilaj)
        {
        if (utilaj.Length > 50)
            {
                return false;
            }
            return true;
        }
        public static int validateTrueInt(string stoc)
        {
            int.TryParse(stoc,out int result);
            if (result < 1) result = 0;
            return result;
        }
        public static bool validateSelected(DataGridView grid)
        {
            if (grid.SelectedRows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static decimal validateDecimal(string stoc)
        {
          decimal.TryParse(stoc, out decimal result);
            if (result < 1) result = 0;
            return result;
        }
        public static bool validareUser(string username)
        {
            string pattern = @"[a-zA-Z_.0-9]+$";
            return Regex.IsMatch(username, pattern);
        }
        public static bool validareSocietate(string username)
        {
            string pattern = @"[a-zA-Z.0-9]+$";
            return Regex.IsMatch(username, pattern);
        }
        public static bool validatePass(string pass)
        {
            if (pass.Length < 8)
            {
                return false;
            }
            else {
                string Number = @"\d";         
                string UpperCase = @"[A-Z]";
                string lowerCase = @"[a-z]";
                string SpecialChar = @"[!@#$%^&*(),.?\/:{ }|<>]";
                bool containsNumber = Regex.IsMatch(pass, Number);
                bool containsUpperCase = Regex.IsMatch(pass, UpperCase);
                bool containsSpecialChar = Regex.IsMatch(pass, SpecialChar);
                bool lower= Regex.IsMatch(pass, lowerCase);

                return containsNumber && containsUpperCase && containsSpecialChar && lower ;
            }
        }


    }
}
