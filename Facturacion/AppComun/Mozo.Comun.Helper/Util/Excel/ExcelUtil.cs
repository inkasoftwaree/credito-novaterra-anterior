using Mozo.Comun.Helper.Global;

namespace Mozo.Comun.Helper.Util.Excel
{
    public static class ExcelUtil
    {
        public static int? GetRowIndex(string columnName)
        {
            string? onlyLetters = new String(columnName.Where(Char.IsNumber).ToArray());
            return onlyLetters.Num();
        }

        /// <summary>
        /// Given just the column name (no row index), it will return the zero based column index.
        /// Note: This method will only handle columns with a length of up to two (ie. A to Z and AA to ZZ). 
        /// A length of three can be implemented when needed.
        /// </summary>
        /// <param name="columnName">Column Name (ie. A or AB)</param>
        /// <returns>Zero based index if the conversion was successful; otherwise null</returns>
        public static int? GetColumnIndexFromName(string columnName)
        {
            int? columnIndex = null;
            List<string> Letters = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM", "AN", "AO", "AP", "AQ" };
            string? onlyLetters = new String(columnName.Where(Char.IsLetter).ToArray());
            //string[] colLetters = Regex.Split(columnName, "([A-Z]+)");
            //string dd = colLetters.ToString();

            columnIndex = Letters.IndexOf(onlyLetters);

            return columnIndex;


            //int? columnIndex = null;
            //List<char> Letters = new List<char>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J","K","L","M","N","O","P","Q","R","S","T", "U", "V", "W", "X", "Y", "Z", };
            //string[] colLetters = Regex.Split(columnName, "([A-Z]+)");
            //colLetters = colLetters.Where(s => !string.IsNullOrEmpty(s)).ToArray();

            //if (colLetters.Count() <= 2)
            //{
            //    int index = 0;
            //    foreach (string col in colLetters)
            //    {
            //        List<char> col1 = colLetters.ElementAt(index).ToCharArray().ToList();
            //        int? indexValue = Letters.IndexOf(col1.ElementAt(index));

            //        if (indexValue != -1)
            //        {
            //            // The first letter of a two digit column needs some extra calculations
            //            if (index == 0 && colLetters.Count() == 2)
            //            {
            //                columnIndex = columnIndex == null ? (indexValue + 1) * 26 : columnIndex + ((indexValue + 1) * 26);
            //            }
            //            else
            //            {
            //                columnIndex = columnIndex == null ? indexValue : columnIndex + indexValue;
            //            }
            //        }

            //        index++;
            //    }
            //}

            //return columnIndex;
        }


    }
}
