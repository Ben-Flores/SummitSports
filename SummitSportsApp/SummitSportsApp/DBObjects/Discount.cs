using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SummitSportsApp.DBObjects
{
    /// <summary>
    /// Class for creating Discount objects representing discounts retrieved from the database. Includes a ToString() method for textual visualization of a retrieved discount's fields.
    /// </summary>
    internal class Discount
    {
        public int discountID;
        public string discountCode;
        public int discountLevel;
        public int inventoryID;
        public int discountType;
        public decimal discountPercentage;
        public decimal discountDollarAmount;

        public override string ToString()
        {
            return discountID.ToString() + " " + discountCode + " " + discountLevel.ToString() + " " + inventoryID.ToString() + " " + discountType.ToString() + " " + discountPercentage.ToString() + " " + discountDollarAmount.ToString();
        }
    }
}
