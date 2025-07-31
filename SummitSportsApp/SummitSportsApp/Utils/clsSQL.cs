using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
using System.Runtime.InteropServices;
using System.IO;
using SummitSportsApp.DBObjects;

namespace SummitSportsApp.Utils
{
    /// <summary>
    /// Handles database connection, queries, and database-related app operations.
    /// </summary>
    internal class clsSQL
    {
        private static string installPath = Path.Combine(Application.StartupPath, "inew233x.db");
        private static string targetPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Summit Sports\\inew233x.db");
        private static string targetFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Summit Sports");
        private static string CONNECTION_STRING = "Data Source=" + targetPath + ";Version=3";
        private static SQLiteConnection connection;
        private static SQLiteCommand command;
        private static SQLiteDataAdapter dataAdapter;
        private static DataTable dataTable;
        private static DataTable customersTable;
        private static bool isDisposed = false;

        public static DataTable DataTable
        {
            get { return dataTable; }
            set { dataTable = value; }
        }
        public static DataTable CustomersTable
        {
            get { return customersTable; }
            set { customersTable = value; }
        }
        /// <summary>
        /// Opens a connection to the local database file using the defined connection string.
        /// Creates database folder and database file if they do not already exist.
        /// </summary>
        /// <returns><c>true</c> if connection is successful, <c>false</c> if connection fails</returns>
        public static bool OpenConnection()
        {
            if (!Directory.Exists(targetFolder))
            {
                Directory.CreateDirectory(targetFolder);
            }
            if (!File.Exists(targetPath))
            {
                try
                {
                    File.Copy(installPath, targetPath);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    MessageBox.Show("Database installation unsuccessful\nSorry, please try again later.", "Error Installing Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            try
            {
                connection = new SQLiteConnection(CONNECTION_STRING);
                connection.Open();
                Debug.WriteLine("Database Connection Opened Successfully");
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Database connection unsuccessful\nSorry, please try again later.", "Error Opening Database Connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Closes and disposes of all database connection related objects (SQLiteConnection, SQLiteCommand, SQLiteDataAdapter, results DataTable)
        /// </summary>
        public static void CloseConnection()
        {
            try
            {
                if (connection != null && !isDisposed)
                {
                   connection.Close();
                   connection.Dispose();
                   isDisposed = true;
                }
                if (command != null)
                    command.Dispose();
                if (dataAdapter != null)
                    dataAdapter.Dispose();
                if (DataTable != null)
                    dataTable.Dispose();
                Debug.WriteLine("Database Connection Closed Successfully.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Database connection unable to close", "Error Closing Database Connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region logon
        /// <summary>
        /// Queries the database for all non-disabled and non-deleted user details, and compares the results to the user-inputted credentials to verify login.
        /// </summary>
        /// <param name="user">User-inputted username</param>
        /// <param name="pass">User-inputted password</param>
        /// <param name="lblError">Winforms Label used to show an error message to the user</param>
        /// <param name="personID">Stores the verified user's identifying database PersonID</param>
        /// <returns>The user's database PositionID if verification succeeds, <c>0</c> if verification is unsuccessful</returns>
        public static int VerifyUser(string user, string pass, Label lblError, ref int personID)
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select LogonName, Password, PositionID, PersonID From Logon Where (AccountDisabled = 0 OR AccountDisabled Is Null) AND (AccountDeleted = 0 OR AccountDeleted Is Null)", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);

                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    DataRow row = dataTable.Rows[i];
                    if (row["LogonName"].ToString().ToLower() == user.ToLower())
                    {
                        if (row["Password"].ToString() == pass)
                        {
                            personID = Convert.ToInt32(row["PersonID"]);
                            return Convert.ToInt32(row["PositionID"]);
                        }
                        else
                        {
                            lblError.Text = "Incorrect password.";
                            return 0;
                        }
                    }
                }
                lblError.Text = "Username not found.";
                return 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to verify credentials.\nSorry, please try again later.", "Error Logging In", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }
        /// <summary>
        /// Queries the database for all non-disabled and non-deleted usernames, and compares the results to the user-inputted username to verify it is present in the database.
        /// </summary>
        /// <param name="user">User-inputted username</param>
        /// <param name="lblError">Winforms Label used to show an error message to the user</param>
        /// <returns><c>1</c> if username is found, <c>0</c> if it isn't</returns>
        public static int VerifyUser(string user, Label lblError)
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select LogonName From Logon Where (AccountDisabled = 0 OR AccountDisabled Is Null) AND (AccountDeleted = 0 OR AccountDeleted Is Null)", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);

                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    DataRow row = dataTable.Rows[i];
                    if (row["LogonName"].ToString().ToLower() == user.ToLower())
                    {
                        return 1;
                    }
                }
                lblError.Text = "Username not found.";
                return 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to verify credentials.\nSorry, please try again later.", "Error Logging In", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }
        /// <summary>
        /// Queries the database for all non-disabled and non-deleted usernames, and compares the results to the user-inputted username to verify it is not present in the database and thus unique.
        /// </summary>
        /// <param name="user">User-inputted username</param>
        /// <returns><c>1</c> if username is found, <c>0</c> if it isn't</returns>
        public static int VerifyUser(string user)
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select LogonName From Logon Where (AccountDisabled = 0 OR AccountDisabled Is Null) AND (AccountDeleted = 0 OR AccountDeleted Is Null)", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);

                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    DataRow row = dataTable.Rows[i];
                    if (row["LogonName"].ToString().ToLower() == user.ToLower())
                    {
                        return 1;
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to verify credentials.\nSorry, please try again later.", "Error Logging In", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }
        /// <summary>
        /// Queries the database for all security questions and their SetID. Sorts the security questions by SetID into ComboBoxes to display to the user and into lists for storing the QuestionID.
        /// </summary>
        /// <param name="question1">WinForms ComboBox for displaying the first set of security questions.</param>
        /// <param name="question2">WinForms ComboBox for displaying the second set of security questions.</param>
        /// <param name="question3">WinForms ComboBox for displaying the third set of security questions.</param>
        /// <param name="set1">int List for storing the first set of security questions' QuestionID</param>
        /// <param name="set2">int List for storing the second set of security questions' QuestionID</param>
        /// <param name="set3">int List for storing the third set of security questions' QuestionID</param>
        /// <param name="form">Register Form to be closed if an exception occurs</param>
        public static void PopulateQuestions(ComboBox question1, ComboBox question2, ComboBox question3, ref List<int>set1, ref List<int> set2, ref List<int> set3, frmRegister form)
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select * From SecurityQuestions", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);

                foreach (DataRow row in dataTable.Rows) 
                {
                    if (Convert.ToInt32(row["SetID"]) == 1)
                    {
                        question1.Items.Add(row["QuestionPrompt"]);
                        set1.Add(Convert.ToInt32(row["QuestionID"]));
                    }
                    else if (Convert.ToInt32(row["SetID"]) == 2)
                    {
                        question2.Items.Add(row["QuestionPrompt"]);
                        set2.Add(Convert.ToInt32(row["QuestionID"]));
                    }
                    else if (Convert.ToInt32(row["SetID"]) == 3)
                    {
                        question3.Items.Add(row["QuestionPrompt"]);
                        set3.Add(Convert.ToInt32(row["QuestionID"]));
                    }
                }

                question1.SelectedIndex = 0;
                question2.SelectedIndex = 0;
                question3.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to retrieve security questions.\nSorry, please try again later.", "Error Retrieving Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                form.Close();
            }
        }
        /// <summary>
        /// Queries the database for a specific user's security questions and answers. Displays security questions on Labels and adds answers to a string List.
        /// </summary>
        /// <param name="user">User-inputted username</param>
        /// <param name="question1">WinForms Label for displaying the first security question</param>
        /// <param name="question2">WinForms Label for displaying the second security question</param>
        /// <param name="question3">WinForms Label for displaying the third security question</param>
        /// <param name="answers">string List for storing the user's security question answers</param>
        /// <param name="form">Password reset Form to be closed if an exception occurs</param>
        public static void FetchQuestions(string user, Label question1, Label question2, Label question3, ref List<string> answers, Form form)
        {
            try
            {
                int q1, q2, q3;

                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select FirstChallengeQuestion, SecondChallengeQuestion, ThirdChallengeQuestion, FirstChallengeAnswer, SecondChallengeAnswer, ThirdChallengeAnswer From Logon Where LogonName = '" + user +  "' Collate NOCASE;", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);

                DataRow row = dataTable.Rows[0];

                q1 = Convert.ToInt32(row[0]);
                q2 = Convert.ToInt32(row[1]);
                q3 = Convert.ToInt32(row[2]);

                answers.Add(row[3].ToString());
                answers.Add(row[4].ToString());
                answers.Add(row[5].ToString());

                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select QuestionPrompt, QuestionID From SecurityQuestions Where QuestionID = " + q1 + " or QuestionID = " + q2 + " or QuestionID = " + q3 + ";", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);

                foreach (DataRow prompt in dataTable.Rows)
                {
                    if (Convert.ToInt32(prompt["QuestionID"]) == q1)
                    {
                        question1.Text = prompt["QuestionPrompt"].ToString();
                    }
                    else if (Convert.ToInt32(prompt["QuestionID"]) == q2)
                    {
                        question2.Text = prompt["QuestionPrompt"].ToString();
                    }
                    else if (Convert.ToInt32(prompt["QuestionID"]) == q3)
                    {
                        question3.Text = prompt["QuestionPrompt"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to retrieve security questions.\nSorry, please try again later.", "Error Retrieving Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                form.Close();
            }
        }
        /// <summary>
        /// Creates the insert command for adding a new user to the database based on a NewUser object using a StringBuilder
        /// </summary>
        /// <param name="n">The NewUser object containing all the new user's information to be added to the database</param>
        /// <param name="position">int indicating what position the user will be added as (1000 for manager, 1001 for employee, 1002 for customer)</param>
        /// <param name="form">Register form to be closed if an exception occurs while inserting the new user</param>
        public static void CreateNewUser(NewUser n, int position, frmRegister form)
        {
            try
            {
                StringBuilder cmd = new StringBuilder();


                // Person Table Command
                cmd.Append("Insert Into Person (NameFirst, NameLast, Address1, City, State, Zipcode");

                if (n.title != "")
                    cmd.Append(", Title");
                if (n.mName != "")
                    cmd.Append(", NameMiddle");
                if (n.suffix != "")
                    cmd.Append(", Suffix");
                if (n.addy2 != "")
                    cmd.Append(", Address2");
                if (n.addy3 != "")
                    cmd.Append(", Address3");
                if (n.email != "")
                    cmd.Append(", Email");
                if (n.phone1 != "")
                    cmd.Append(", PhonePrimary");
                if (n.phone2 != "")
                    cmd.Append(", PhoneSecondary");

                cmd.Append(") " +
                    //"Output INSERTED.PersonID " +
                    "Values ('" + n.fName + "', '" + n.lName + "', '" + n.addy1 + "', '" + n.city + "', '" + n.state + "', '" + n.zip + "'");

                if (n.title != "")
                    cmd.Append(", '" + n.title + "'");
                if (n.mName != "")
                    cmd.Append(", '" + n.mName + "'");
                if (n.suffix != "")
                    cmd.Append(", '" + n.suffix + "'");
                if (n.addy2 != "")
                    cmd.Append(", '" + n.addy2 + "'");
                if (n.addy3 != "")
                    cmd.Append(", '" + n.addy3 + "'");
                if (n.email != "")
                    cmd.Append(", '" + n.email + "'");
                if (n.phone1 != "")
                    cmd.Append(", '" + n.phone1 + "'");
                if (n.phone2 != "")
                    cmd.Append(", '" + n.phone2 + "'");

                cmd.Append(");");

                command = new SQLiteCommand(cmd.ToString(), connection);
                command.ExecuteNonQuery();
                cmd.Clear();

                command = new SQLiteCommand("Select last_insert_rowid()", connection);
                int personID = Convert.ToInt32(command.ExecuteScalar());

                cmd.Clear();

                cmd.Append("Insert Into Logon (PersonID, LogonName, Password, FirstChallengeQuestion, FirstChallengeAnswer, SecondChallengeQuestion, SecondChallengeAnswer, ThirdChallengeQuestion, ThirdChallengeAnswer, PositionID) Values (" +
                    personID + ", '" + n.user + "', '" + n.pass + "', " + n.question1 + ", '" + n.answer1 + "', " + n.question2 + ", '" + n.answer2 + "', " + n.question3 + ", '" + n.answer3 + "', " + position +");");

                command = new SQLiteCommand(cmd.ToString(), connection);
                command.ExecuteNonQuery();

                MessageBox.Show("Your account has been registered!", "Registration Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                form.Close();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to save your account.\nSorry, please try again later.", "Error Registering Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                form.Close();
            }
        }
        /// <summary>
        /// Updates a specific user's password in the database.
        /// </summary>
        /// <param name="user">User to have password changed</param>
        /// <param name="pass">New password to update into database</param>
        /// <param name="form">Password reset Form to be closed if an exception occurs</param>
        public static void ResetPassword(string user, string pass, Form form)
        {
            try
            {
                command = new SQLiteCommand("Update Logon Set Password = '" + pass + "' Where LogonName = '" + user + "';", connection);
                command.ExecuteNonQuery();
                MessageBox.Show("Your password has been reset!", "Password Reset Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                form.Close();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to reset your password.\nSorry, please try again later.", "Password Reset Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                form.Close();
            }
        }

        #endregion

        #region customer

        private static List<Category> categoriesList = new List<Category>();
        public static List<Category> CategoriesList
        {
            get { return categoriesList; }
        }
        /// <summary>
        /// Queries the database for all InventoryIDs associated with a specific personID and stores them in an int List.
        /// </summary>
        /// <param name="personID">The user ID to query favorites for</param>
        /// <param name="favorites">int List for storing all associated InventoryIDs</param>
        public static void GetCustomerFavorites(int personID, ref List<int> favorites)
        {
            try
            {
                favorites.Clear();
                command = new SQLiteCommand("Select InventoryID From Favorites Where PersonID = " + personID + ";", connection);
                SQLiteDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    favorites.Add(reader.GetInt32(0));
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                throw ex;
            }
        }
        /// <summary>
        /// Inserts a new favorited InventoryID and the associated PersonID (account) into the database.
        /// </summary>
        /// <param name="personID">The user ID to associate the new favorited InventoryID with</param>
        /// <param name="favoriteID">The InventoryID of the favorited item to be added</param>
        /// <returns></returns>
        public static bool AddFavorite (int personID, int favoriteID)
        {
            try
            {
                OpenConnection();
                string cmd = "Insert Into Favorites (PersonID, InventoryID) Values (" + personID + ", " + favoriteID + ");";
                command = new SQLiteCommand(cmd, connection);
                command.ExecuteNonQuery();
                CloseConnection();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                // MessageBox.Show(ex.Message);
                MessageBox.Show("Unable to add item to favorites.\nSorry, please try again later.", "Error Adding Favorites", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Deletes a favorited InventoryID and the associated PersonID (account) from the database.
        /// </summary>
        /// <param name="personID">The user ID the InventoryID to be deleted is associated with</param>
        /// <param name="inventoryID">The InventoryID of the favorited item to be deleted</param>
        /// <returns></returns>
        public static bool RemoveFavorite (int personID, int inventoryID)
        {
            try
            {
                OpenConnection();
                string cmd = "Delete From Favorites Where PersonID = " + personID + " And InventoryID = " + inventoryID + ";";
                command = new SQLiteCommand(cmd, connection);
                command.ExecuteNonQuery();
                CloseConnection();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                // MessageBox.Show(ex.Message);
                MessageBox.Show("Unable to remove item from favorites.\nSorry, please try again later.", "Error Removing Favorites", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Queries the database for all customer-related inventory information and displays inventory items in a DataGridView and inventory categories in a CheckedListBox
        /// </summary>
        /// <param name="dgv">WinForms DataGridView inventory items and details will be displayed on</param>
        /// <param name="clb">WinForms CheckedListBox inventory categories will be displayed on</param>
        /// <param name="form">Shop Form to be closed if an exception occurs</param>
        public static void GetCustomerInventory(DataGridView dgv, CheckedListBox clb, Form form)
        {
            try
            {
                GetCategories(clb);
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select InventoryID, ItemName, ItemDescription, i.CategoryID, CategoryName, RetailPrice, Quantity, ItemImage From Inventory as i Join Categories as c On i.CategoryID = c.CategoryID Where Discontinued = 0 OR Discontinued Is Null Order By i.CategoryID, ItemName;", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);

                dgv.AutoGenerateColumns = false;
                dgv.DataSource = dataTable;
                dgv.Columns["inventoryID"].DataPropertyName = "InventoryID";
                dgv.Columns["itemName"].DataPropertyName = "ItemName";
                dgv.Columns["categoryName"].DataPropertyName = "CategoryName";
                dgv.Columns["retailPrice"].DataPropertyName = "RetailPrice";
                dgv.Columns["quantity"].DataPropertyName = "Quantity";
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to get inventory items.\nSorry, please try again later.", "Inventory Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                form.Close();
            }
        }
        /// <summary>
        /// Queries the database for all inventory categories and displays them in a CheckedListBox for user sorting purposes
        /// </summary>
        /// <param name="clb">WinForms CheckedListBox inventory categories will be displayed on</param>
        public static void GetCategories(CheckedListBox clb)
        {
            categoriesList.Clear();
            clb.Items.Clear();
            try
            {
                command = new SQLiteCommand("Select CategoryID, CategoryName From Categories;", connection);
                SQLiteDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    categoriesList.Add(new Category(reader.GetInt32(0), reader.GetString(1)));
                }
                foreach (Category category in categoriesList)
                {
                    clb.Items.Add(category.categoryName);
                    clb.SetItemChecked(clb.Items.Count  - 1, true);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                throw ex;
            }
        }
        /// <summary>
        /// Queries the database for a discount code matching user input in a TextBox and creates a corresponding Discount object if one is found
        /// </summary>
        /// <param name="codeBox">WinForms TextBox for user-inputted codes</param>
        /// <param name="discount">Discount object to hold discount details if found</param>
        /// <returns><c>true</c> if valid discount code is found, <c>false</c> if it is not found or expired</returns>
        public static bool FindDiscount(TextBox codeBox, ref Discount discount)
        {
            try
            {
                command = new SQLiteCommand("Select DiscountID, DiscountCode, DiscountLevel, InventoryID, DiscountType, DiscountPercentage, DiscountDollarAmount, ExpirationDate From Discounts Where DiscountCode = '" + codeBox.Text.ToUpper() + "';", connection);
                SQLiteDataReader reader = command.ExecuteReader();
                if (!reader.HasRows)
                {
                    codeBox.ForeColor = System.Drawing.Color.Crimson;
                    reader.Close();
                    return false;
                }
                else
                {
                    while (reader.Read())
                    {
                        if (reader.GetDateTime(7) < DateTime.Now.Date) // expired?
                        {
                            codeBox.ForeColor = System.Drawing.Color.Crimson;
                            reader.Close();
                            return false;
                        }
                        else
                        {
                            discount = new Discount();
                            discount.discountID = reader.GetInt32(0);
                            discount.discountCode = reader.GetString(1);
                            discount.discountLevel = reader.GetInt32(2);
                            if (reader[3] != DBNull.Value)
                                discount.inventoryID = reader.GetInt32(3);
                            discount.discountType = reader.GetInt32(4);
                            if (reader[5] != DBNull.Value)
                                discount.discountPercentage = reader.GetDecimal(5);
                            if (reader[6] != DBNull.Value)
                                discount.discountDollarAmount = reader.GetDecimal(6);
                            reader.Close();
                            return true;
                        }
                    }
                }
                // reader.Close();
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to get discount codes.\nSorry, please try again later.", "Discount Code Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Queries the database for a PersonID's various name columns and parses them into a string
        /// </summary>
        /// <param name="personID">The PersonID to retrieve a name for</param>
        /// <returns>The PersonID's full name parsed as a string</returns>
        public static string FindName(int personID)
        {
            try
            {
                command = new SQLiteCommand("Select NameFirst, NameLast From Person as p Join Logon as l On p.PersonID = l.PersonID Where p.PersonID = " + personID + ";", connection);
                SQLiteDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string fullName = reader.GetString(0) + " " + reader.GetString(1);
                    reader.Close();
                    return fullName;
                }
                reader.Close();
                return "";
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                // MessageBox.Show("Unable to get customer details.\nSorry, please try again later.", "Customer Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }
        }
        /// <summary>
        /// Loops through all the InventoryIDs stored in the Shop or POS cart List and updates the database quantities for those items using the Quantities List
        /// </summary>
        /// <returns><c>true</c> if the quantities are successfully updated, <c>false</c> if they are not</returns>
        public static bool UpdateDatabaseQuantities()
        {
            try
            {
                for (int i = 0; i < frmCart.InventoryIDs.Count; i++)
                {
                    command = new SQLiteCommand("Update Inventory Set Quantity = Quantity - " + frmCart.Quantities[i] + " Where InventoryID = " + frmCart.InventoryIDs[i] + ";", connection);
                    command.ExecuteNonQuery();
                }
                for (int i = 0; i < frmPOSCart.InventoryIDs.Count; i++)
                {
                    command = new SQLiteCommand("Update Inventory Set Quantity = Quantity - " + frmPOSCart.Quantities[i] + " Where InventoryID = " + frmPOSCart.InventoryIDs[i] + ";", connection);
                    command.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to complete order.\nSorry, please try again later.", "Customer Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Uses an Order object to insert all details of a newly completed transaction into the database.
        /// </summary>
        /// <param name="order">Order object containing all details of the order</param>
        /// <param name="orderID">int to hold the new OrderID and use it in receipt operations</param>
        /// <returns><c>true</c> if order is successfully added to database, <c>false</c> if it is not</returns>
        public static bool InsertOrder(Order order, ref int orderID)
        {
            try
            {
                StringBuilder cmd = new StringBuilder();

                cmd.Append("Insert into Orders (PersonID, OrderDate, CC_Number, ExpDate, CCV");
                if (order.discount != null && order.discount.discountLevel == 0)
                    cmd.Append(", DiscountID");
                if (order.managerID != 0)
                    cmd.Append(", EmployeeID");
                cmd.Append(") " + /*Output INSERTED.OrderID */ "Values (" + order.personID + ", '" + DateTime.Now.ToString("yyyy-MM-dd") + "', '" + order.cardNumber + "', '" + order.expDate + "', '" + order.ccv + "'");
                if (order.discount != null && order.discount.discountLevel == 0)
                    cmd.Append(", " + order.discount.discountID);
                if (order.managerID != 0)
                    cmd.Append(", " + order.managerID);
                cmd.Append(");");

                command = new SQLiteCommand(cmd.ToString(), connection);
                command.ExecuteNonQuery();
                cmd.Clear();

                command = new SQLiteCommand("Select last_insert_rowid()", connection);
                int OrderID = Convert.ToInt32(command.ExecuteScalar());
                orderID = OrderID;

                cmd.Clear();

                for (int i = 0; i < order.inventoryIDs.Count; i++) {
                    cmd.Append("Insert into OrderDetails (OrderID, InventoryID, Quantity");
                    if (order.discount != null && order.discount.inventoryID == order.inventoryIDs[i])
                        cmd.Append(", DiscountID");
                    cmd.Append(") Values (" + OrderID + ", " + order.inventoryIDs[i] + ", " + order.quantities[i]);
                    if (order.discount != null && order.discount.inventoryID == order.inventoryIDs[i])
                        cmd.Append(", " + order.discount.discountID);
                    cmd.Append(");");

                    command = new SQLiteCommand (cmd.ToString(), connection);
                    command.ExecuteNonQuery();
                    cmd.Clear();
                }

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to complete order.\nSorry, please try again later.", "Customer Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        #endregion

        #region manager
        /// <summary>
        /// Queries the database for all customers and their details and displays them in a DataGridView to the user (used for POS functionality)
        /// </summary>
        /// <param name="dgv">WinForms DataGridView for displaying the customers and details to the user</param>
        /// <param name="form">POS or Reports Form to be closed if an exception occurs</param>
        public static void GetCustomers(DataGridView dgv, Form form)
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                customersTable = new DataTable();
                command = new SQLiteCommand("Select PersonID, (Coalesce((Title || ' '), '') || NameFirst || ' ' || Coalesce((NameMiddle || ' '), '') || NameLast || Coalesce((' ' || Suffix), '')) as [FullName], Email, PhonePrimary, PhoneSecondary From Person Where PersonDeleted = 0 OR PersonDeleted Is Null Order By PersonID;", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(customersTable);

                dgv.AutoGenerateColumns = false;
                dgv.DataSource = customersTable;
                dgv.Columns["ID"].DataPropertyName = "PersonID";
                dgv.Columns["name"].DataPropertyName = "FullName";
                dgv.Columns["email"].DataPropertyName = "Email";
                dgv.Columns["phone1"].DataPropertyName = "PhonePrimary";
                dgv.Columns["phone2"].DataPropertyName = "PhoneSecondary";
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to fetch customers.\nSorry, please try again later.", "Customer Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                form.Close();
            }
        }
        /// <summary>
        /// Queries the database for all customers and all their details and displays them in a DataGridView to the user (used for editing users functionality)
        /// </summary>
        /// <param name="dgv">WinForms DataGridView for displaying the customers and details to the user</param>
        /// <param name="form">Users Form to be closed if an exception occurs</param>
        public static void GetCustomersToEdit(DataGridView dgv, Form form)
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                customersTable = new DataTable();
                command = new SQLiteCommand("Select PersonID, (Coalesce((Title || ' '), '') || NameFirst || ' ' || Coalesce((NameMiddle || ' '), '') || NameLast || Coalesce((' ' || Suffix), '')) as [FullName], Title, NameFirst, NameMiddle, NameLast, Suffix, Address1, Address2, Address3, City, Zipcode, State, Email, PhonePrimary, PhoneSecondary From Person Order By PersonID;", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(customersTable);

                dgv.AutoGenerateColumns = false;
                dgv.DataSource = customersTable;
                dgv.Columns["ID"].DataPropertyName = "PersonID";
                dgv.Columns["name"].DataPropertyName = "FullName";
                dgv.Columns["email"].DataPropertyName = "Email";
                dgv.Columns["phone1"].DataPropertyName = "PhonePrimary";
                dgv.Columns["phone2"].DataPropertyName = "PhonrSecondary";
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to fetch customers.\nSorry, please try again later.", "Customer Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                form.Close();
            }
        }
        /// <summary>
        /// Queries the database for all manager-related inventory information and displays inventory items in a DataGridView and inventory categories in a CheckedListBox
        /// </summary>
        /// <param name="dgv">WinForms DataGridView inventory items and details will be displayed on</param>
        /// <param name="clb">WinForms CheckedListBox inventory categories will be displayed on</param>
        /// <param name="form">Shop Form to be closed if an exception occurs</param>
        public static void GetManagerInventory(DataGridView dgv, CheckedListBox clb, Form form)
        {
            try
            {
                GetCategories(clb);
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select InventoryID, ItemName, ItemDescription, i.CategoryID, CategoryName, RetailPrice, Cost, Quantity, RestockThreshold, ItemImage, Discontinued From Inventory as i Join Categories as c On i.CategoryID = c.CategoryID Order By i.CategoryID, ItemName;", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);

                dgv.AutoGenerateColumns = false;
                dgv.DataSource = dataTable;
                dgv.Columns["inventoryID"].DataPropertyName = "InventoryID";
                dgv.Columns["itemName"].DataPropertyName = "ItemName";
                dgv.Columns["categoryName"].DataPropertyName = "CategoryName";
                dgv.Columns["retailPrice"].DataPropertyName = "RetailPrice";
                dgv.Columns["cost"].DataPropertyName = "Cost";
                dgv.Columns["quantity"].DataPropertyName = "Quantity";
                dgv.Columns["restockThreshold"].DataPropertyName = "RestockThreshold";
                dgv.Columns["discontinued"].DataPropertyName = "Discontinued";

            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to get inventory items.\nSorry, please try again later.", "Inventory Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                form.Close();
            }
        }
        /// <summary>
        /// Queries the database for all manager-related inventory information and stores it in a DataTable for future report printing
        /// </summary>
        /// <returns><c>true</c> if query successfully returns inventory info, <c>false</c> if query fails</returns>
        public static bool GetInventory()
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select InventoryID, ItemName, i.CategoryID, CategoryName, RetailPrice, Cost, Quantity, RestockThreshold, Discontinued From Inventory as i Join Categories as c On i.CategoryID = c.CategoryID Order By c.CategoryID, InventoryID, ItemName;", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to get inventory items.\nSorry, please try again later.", "Inventory Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Queries the database for all manager-related AVAILABLE inventory information and stores it in a DataTable for future report printing
        /// </summary>
        /// <returns><c>true</c> if query successfully returns inventory info, <c>false</c> if query fails</returns>
        public static bool GetAvailableInventory()
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select InventoryID, ItemName, i.CategoryID, CategoryName, RetailPrice, Cost, Quantity, RestockThreshold, Discontinued From Inventory as i Join Categories as c On i.CategoryID = c.CategoryID Where Discontinued = 0 OR Discontinued Is Null Order By c.CategoryID, InventoryID, ItemName;", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to get inventory items.\nSorry, please try again later.", "Inventory Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Queries the database for all manager-related RESTOCK inventory information and stores it in a DataTable for future report printing
        /// </summary>
        /// <returns><c>true</c> if query successfully returns inventory info, <c>false</c> if query fails</returns>
        public static bool GetRestockInventory()
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select InventoryID, ItemName, i.CategoryID, CategoryName, RetailPrice, Cost, Quantity, RestockThreshold, Discontinued From Inventory as i Join Categories as c On i.CategoryID = c.CategoryID Where (Discontinued = 0 OR Discontinued Is Null) AND (Quantity <= RestockThreshold) Order By c.CategoryID, InventoryID, ItemName;", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to get inventory items.\nSorry, please try again later.", "Inventory Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Queries the database for customers' account information and stores it in a DataTable for future report printing
        /// </summary>
        /// <returns><c>true</c> if query successfully returns customers' info, <c>false</c> if query fails</returns>
        public static bool GetCustomersRep()
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select p.PersonID, LogonName, (Coalesce((Title || ' '), '') || NameFirst || ' ' || Coalesce((NameMiddle || ' '), '') || NameLast || Coalesce((' ' || Suffix), '')) as [FullName], Address1, Address2, Address3, City, Zipcode, State, Email, PhonePrimary, PhoneSecondary, AccountDisabled From Person as p Join Logon as l On p.PersonID = L.PersonID Where (PersonDeleted = 0 OR PersonDeleted Is Null) AND (PositionID = 1002) Order By p.PersonID;", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to get customers.\nSorry, please try again later.", "Customer Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Queries the database for employees' account information and stores it in a DataTable for future report printing
        /// </summary>
        /// <returns><c>true</c> if query successfully returns employees' info, <c>false</c> if query fails</returns>
        public static bool GetEmployeesRep()
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select p.PersonID, LogonName, (Coalesce((Title || ' '), '') || NameFirst || ' ' || Coalesce((NameMiddle || ' '), '') || NameLast || Coalesce((' ' || Suffix), '')) as [FullName], Address1, Address2, Address3, City, Zipcode, State, Email, PhonePrimary, PhoneSecondary, AccountDisabled From Person as p Join Logon as l On p.PersonID = L.PersonID Where (PersonDeleted = 0 OR PersonDeleted Is Null) AND (PositionID != 1002) Order By p.PersonID;", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to get employees.\nSorry, please try again later.", "Employee Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Queries the database for favorited items' information and stores it in a DataTable for future report printing
        /// </summary>
        /// <returns><c>true</c> if query successfully returns favorited items' info, <c>false</c> if query fails</returns>
        public static bool GetFavoritesRep()
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select Count(f.InventoryID) as Count, i.InventoryID, ItemName, i.CategoryID, CategoryName, RetailPrice, Cost, Quantity, RestockThreshold, Discontinued From Favorites as f Join Inventory as i On f.InventoryID = i.InventoryID Join Categories as c On i.CategoryID = c.CategoryID Where (Discontinued = 0 OR Discontinued Is Null) Group By f.InventoryID Order By Count Desc, c.CategoryID, i.InventoryID, ItemName;", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to get favorites.\nSorry, please try again later.", "Favorites Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Queries the database for sales information and details within the specified date range and stores it in a DataTable for future report printing
        /// </summary>
        /// <param name="start">Start Date as a string</param>
        /// <param name="end">End Date as a string</param>
        /// <returns><c>true</c> if query successfully returns sales info, <c>false</c> if query fails</returns>
        public static bool GetSales(string start, string end)
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select o.OrderID, OrderDate, o.PersonID, (p.NameFirst + ' ' + p.NameLast) as [Name], ItemName, d.Quantity, (d.Quantity * RetailPrice) as [Total] From Orders as o Join OrderDetails as d On o.OrderID = d.OrderID Join Inventory as i on d.InventoryID = i.InventoryID Join Person as p On o.PersonID = p.PersonID Where OrderDate Between '" + start + "' And '" + end + "' Order By OrderDate, o.OrderID;", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to get sales.\nSorry, please try again later.", "Sales Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Queries the database for sales information and details within the specified date range for the specified customer and stores it in a DataTable for future report printing
        /// </summary>
        /// <param name="start">Start Date as a string</param>
        /// <param name="end">End Date as a string</param>
        /// <param name="personID">Customer's personID</param>
        /// <returns><c>true</c> if query successfully returns sales info, <c>false</c> if query fails</returns>
        public static bool GetSales(string start, string end, int personID)
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select o.OrderID, OrderDate, o.PersonID, (p.NameFirst + ' ' + p.NameLast) as [Name], ItemName, d.Quantity, (d.Quantity * RetailPrice) as [Total] From Orders as o Join OrderDetails as d On o.OrderID = d.OrderID Join Inventory as i on d.InventoryID = i.InventoryID Join Person as p On o.PersonID = p.PersonID Where (p.PersonID = " + personID + ") AND (OrderDate Between '" + start + "' And '" + end + "') Order By OrderDate, o.OrderID;", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to get sales.\nSorry, please try again later.", "Sales Request Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Updates a specific inventory item's details in the database based on user inputted values
        /// </summary>
        /// <param name="id">Item to be edited's InventoryID</param>
        /// <param name="name">Item's new name</param>
        /// <param name="description">Item's updated description</param>
        /// <param name="price">Item's new price</param>
        /// <param name="cost">Item's new wholesale cost</param>
        /// <param name="qty">Item's updated quantity</param>
        /// <param name="thr">Item's updated restock threshold</param>
        /// <returns><c>true</c> if item details are successfully updated, <c>false</c> if if they are not</returns>
        public static bool UpdateInventoryRow(int id, string name, string description, decimal price, decimal cost, int qty, int thr)
        {
            try
            {
                command = new SQLiteCommand("Update Inventory Set ItemName = '" + name + "', ItemDescription = '" + description + "', RetailPrice = Cast(" + price + " as REAL), Cost = Cast(" + cost + " as REAL), Quantity = " + qty + ", RestockThreshold = " + thr + " Where InventoryID = " + id + ";", connection);
                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to update inventory item.\nSorry, please try again later.", "Inventory Update Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Updates a specific user's details and information in the database based on user inputted values
        /// </summary>
        /// <param name="personID">User to be edited's PersonID</param>
        /// <param name="fname">User's new first name</param>
        /// <param name="lname">User's new last name</param>
        /// <param name="addy1">User's updated first address line</param>
        /// <param name="city">User's updated city</param>
        /// <param name="state">User's updated state</param>
        /// <param name="zip">User's updated zip code</param>
        /// <param name="email">User's updated email</param>
        /// <param name="phone1">User's updated primary phone number</param>
        /// <param name="phone2">User's updated secondary phone number</param>
        /// <param name="title">User's new name title</param>
        /// <param name="mname">User's new middle name</param>
        /// <param name="suffix">User's new name suffix</param>
        /// <param name="addy2">User's updated second address line</param>
        /// <param name="addy3">User's updated third address line</param>
        /// <returns><c>true</c> if user's details and info are successfully updated, <c>false</c> if if they are not</returns>
        public static bool UpdateCustomerRow(int personID, string fname, string lname, string addy1, string city, string state, string zip, string email, string phone1, string phone2, string title, string mname, string suffix, string addy2, string addy3)
        {
            try
            {
                StringBuilder cmd = new StringBuilder();


                // Person Table Command
                cmd.Append("Update Person Set NameFirst = '" + fname + "', NameLast = '" + lname + "', Address1 = '" + addy1 + "', City = '" + city + "', State = '" + state + "', Zipcode = '" + zip + "'");

                if (email != "")
                    cmd.Append(", Email = '" + email + "'");
                else
                    cmd.Append(", Email = Null");

                if (phone1 != "")
                    cmd.Append(", PhonePrimary = '" + phone1 + "'");
                else
                    cmd.Append(", PhonePrimary = Null");

                if (phone2 != "")
                    cmd.Append(", PhoneSecondary = '" + phone2 + "'");
                else
                    cmd.Append(", PhoneSecondary = Null");

                if (title != "")
                    cmd.Append(", Title = '" + title + "'");
                else
                    cmd.Append(", Title = Null");

                if (mname != "")
                    cmd.Append(", NameMiddle = '" + mname + "'");
                else
                    cmd.Append(", NameMiddle = Null");

                if (suffix != "")
                    cmd.Append(", Suffix = '" + suffix + "'");
                else
                    cmd.Append(", Suffix = Null");

                if (addy2 != "")
                    cmd.Append(", Address2 = '" + addy2 + "'");
                else
                    cmd.Append(", Address2 = Null");

                if (addy3 != "")
                    cmd.Append(", Address3 = '" + addy3 + "'");
                else
                    cmd.Append(", Address3 = Null");


                cmd.Append(" Where PersonID = " + personID + ";");
                // MessageBox.Show(cmd.ToString());

                command = new SQLiteCommand(cmd.ToString(), connection);
                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to update user record.\nSorry, please try again later.", "User Update Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Discontinues the specified inventory item by updating its row in the database setting the Discontinued column to 1
        /// </summary>
        /// <param name="id">Item to be discontinued's InventoryID</param>
        /// <returns><c>true</c> if item is successfully discontinued, <c>false</c> if if it is not</returns>
        public static bool DiscontinueInventoryRow(int id)
        {
            try
            {
                command = new SQLiteCommand("Update Inventory Set Discontinued = 1 Where InventoryID = " + id + ";", connection);
                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to update inventory item.\nSorry, please try again later.", "Inventory Update Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Disables the specified user's access to the application by updating its row in the database setting the Disabled column to 1
        /// </summary>
        /// <param name="id">User to be disabled's PersonID</param>
        /// <returns><c>true</c> if user is successfully disabled, <c>false</c> if if they are not</returns>
        public static bool DisableUser(int id)
        {
            try
            {
                command = new SQLiteCommand("Update Logon Set AccountDisabled = 1 Where PersonID = " + id + ";", connection);
                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to disable user.\nSorry, please try again later.", "User Update Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Deletes the specified user by updating its row in the database setting the AccountDeleted column to 1
        /// </summary>
        /// <param name="id">User to be deleted's PersonID</param>
        /// <returns><c>true</c> if user is successfully deleted, <c>false</c> if if they are not</returns>
        public static bool DeleteUser(int id)
        {
            try
            {
                command = new SQLiteCommand("Update Logon Set AccountDeleted = 1 Where PersonID = " + id + ";", connection);
                command.ExecuteNonQuery();
                command = new SQLiteCommand("Update Person Set PersonDeleted = 1 Where PersonID = " + id + ";", connection);
                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to delete user.\nSorry, please try again later.", "User Update Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Updates the specified inventory item's image in the database
        /// </summary>
        /// <param name="id">Inventory item's InventoryID</param>
        /// <param name="image">Item's new image as a byre array</param>
        /// <returns></returns>
        public static bool UpdateImage(int id, byte[] image)
        {
            try
            {
                command = new SQLiteCommand("Update Inventory Set ItemImage = (@Image) Where InventoryID = " + id + ";", connection);
                SQLiteParameter cmdParams = command.Parameters.AddWithValue("@Image", image);
                cmdParams.DbType = DbType.Binary;
                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to update inventory item image.\nSorry, please try again later.", "Inventory Update Unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /// <summary>
        /// Queries the database for all inventory categories and their CategoryIDs and populates the names into a ComboBox for user display and the IDs into an int List
        /// </summary>
        /// <param name="cbx">WinForms ComboBox where category names will be displayed</param>
        /// <param name="ids">int List where CategoryIDs will be populated into</param>
        /// <param name="form">New Inventory Form to be closed if an exception occurs</param>
        public static void PopulateCategories(ComboBox cbx, ref List<int> ids, frmNewInventory form)
        {
            try
            {
                dataAdapter = new SQLiteDataAdapter();
                dataTable = new DataTable();
                command = new SQLiteCommand("Select * From Categories", connection);
                dataAdapter.SelectCommand = command;
                dataAdapter.Fill(dataTable);

                foreach (DataRow row in dataTable.Rows)
                {
                    cbx.Items.Add(row["CategoryName"]);
                    ids.Add(Convert.ToInt32(row["CategoryID"]));
                }

                cbx.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to retrieve categories.\nSorry, please try again later.", "Error Retrieving Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                form.Close();
            }
        }
        /// <summary>
        /// Inserts a new inventory item row into the database using user-inputted values
        /// </summary>
        /// <param name="name">New item's name</param>
        /// <param name="description">New item's description</param>
        /// <param name="price">New item's price</param>
        /// <param name="cost">New item's cost</param>
        /// <param name="qty">New item's initial quantity</param>
        /// <param name="thr">New item's restock threshold</param>
        /// <param name="category">New item's stock category</param>
        /// <returns><c>true</c> if item details are successfully inserted, <c>false</c> if if they are not</returns>
        public static bool AddInventoryRow(string name, string description, decimal price, decimal cost, int qty, int thr, int category)
        {
            try
            {
                command = new SQLiteCommand("Insert Into Inventory (ItemName, ItemDescription, CategoryID, RetailPrice, Cost, Quantity, RestockThreshold) Values ('" + name + "', '" + description + "', " + category + ", " + price + ", " + cost + ", " + qty + ", " + thr + ");", connection);
                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Unable to save new item.\nSorry, please try again later.", "Error Saving Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        #endregion
    }
}
