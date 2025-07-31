using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SummitSportsApp.DBObjects
{
    /// <summary>
    /// Class for creating Category objects representing new categories to be added to the database. Includes a field for a CategoryID, a field for a CategoryName, and a constructor.
    /// </summary>
    internal class Category
    {
        public int categoryID;
        public string categoryName;

        public Category(int categoryID, string categoryName)
        {
            this.categoryID = categoryID;
            this.categoryName = categoryName;
        }
    }
}
