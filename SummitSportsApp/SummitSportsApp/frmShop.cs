using SummitSportsApp.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SummitSportsApp.Utils;
using System.Threading;
using System.Diagnostics;

namespace SummitSportsApp
{
    public partial class frmShop : Form
    {

        frmLogon parentForm;
        int personID;

        StringBuilder searchFilter = new StringBuilder();
        StringBuilder categoriesFilter = new StringBuilder();
        StringBuilder favoritesFilter = new StringBuilder();
        List<int> favorites = new List<int>();
        bool favoritesShown = false;

        public frmShop(frmLogon parentForm, int personID)
        {
            InitializeComponent();
            this.parentForm = parentForm;
            this.personID = personID;
            clsSQL.GetCustomerFavorites(personID, ref favorites);
            clsSQL.GetCustomerInventory(dgvItems, clbCategories, this);
            MarkCustomerFavorites();
            frmCart.InventoryIDs.Clear();
            frmCart.Quantities.Clear();
            frmPOSCart.InventoryIDs.Clear();
            frmPOSCart.Quantities.Clear();
        }

        public frmShop(frmLogon parentForm, bool guest)
        {
            InitializeComponent();
            this.parentForm = parentForm;
            clsSQL.GetCustomerInventory(dgvItems, clbCategories, this);
            btnAdd.Visible = false;
            btnRemove.Visible = false;
            btnFavorite.Visible = false;
            lblGuest.Visible = true;
            frmCart.InventoryIDs.Clear();
            frmCart.Quantities.Clear();
            frmPOSCart.InventoryIDs.Clear();
            frmPOSCart.Quantities.Clear();
        }

        private void frmShop_Load(object sender, EventArgs e)
        {
            dgvItems.ClearSelection();
        }

        private void frmShop_FormClosed(object sender, FormClosedEventArgs e)
        {
            clsSQL.CloseConnection();
            parentForm.ClearFields();
            parentForm.Show();
        }

        void MarkCustomerFavorites()
        {
            foreach (int inventoryID in favorites)
            {
                foreach (DataGridViewRow row in dgvItems.Rows)
                {
                    if (Convert.ToInt32(row.Cells["InventoryID"].Value) == inventoryID)
                    {
                        row.DefaultCellStyle.BackColor = Color.Gold;
                        break;
                    }
                }

            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void clbCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            string fullFilter;
            // dgvItems.ClearSelection();
            categoriesFilter.Clear();
            categoriesFilter.Append("CategoryID in (");
            foreach (int index in clbCategories.CheckedIndices)
            {
                categoriesFilter.Append(clsSQL.CategoriesList[index].categoryID.ToString() + ", ");
            }
            categoriesFilter.Append("0)");
            // MessageBox.Show(filter.ToString());
            
            if (searchFilter.ToString() != "")
            {
                fullFilter = categoriesFilter.ToString() + " And " + searchFilter.ToString();
            }
            else
            {
                fullFilter = categoriesFilter.ToString();
            }

            if (favoritesShown)
            {
                fullFilter = fullFilter + favoritesFilter.ToString();
            }

            (dgvItems.DataSource as DataTable).DefaultView.RowFilter = fullFilter;
            dgvItems.ClearSelection();
            MarkCustomerFavorites();
        }

        private void tbxSearch_KeyUp(object sender, KeyEventArgs e)
        {
            string fullFilter;
            // dgvItems.ClearSelection();
            searchFilter.Clear();
            searchFilter.Append("ItemName Like '%" + tbxSearch.Text + "%'");

            if (categoriesFilter.ToString() != "")
            {
                fullFilter = categoriesFilter.ToString() + " And " + searchFilter.ToString();
            }
            else
            {
                fullFilter = searchFilter.ToString();
            }

            if (favoritesShown)
            {
                fullFilter = fullFilter + favoritesFilter.ToString();
            }

            (dgvItems.DataSource as DataTable).DefaultView.RowFilter = fullFilter;
            dgvItems.ClearSelection();
            MarkCustomerFavorites();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            tbxSearch.Text = "";
            for (int i = 0; i < clbCategories.Items.Count; i++)
            {
                clbCategories.SetItemChecked(i, true);
            }
            searchFilter.Clear();
            categoriesFilter.Clear();
            favoritesFilter.Clear();
            favoritesShown = false;
            btnFavorites.Text = "View Favorites";
            (dgvItems.DataSource as DataTable).DefaultView.RowFilter = "ItemName Like '%%'";
            dgvItems.ClearSelection();
            MarkCustomerFavorites();
        }

        private void dgvItems_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count > 0)
            {
                // MessageBox.Show(dgvItems.SelectedRows[0].Cells["InventoryID"].Value.ToString());
                // MessageBox.Show(dgvItems.SelectedRows[0].Cells["InventoryID"].Value.GetType().ToString());
                int id = Convert.ToInt32(dgvItems.SelectedRows[0].Cells["InventoryID"].Value);
                DataRow[] result =  clsSQL.DataTable.Select("InventoryID = " + id);
                btnFavorite.Enabled = true;
                if (favorites.Contains(id))
                {
                    btnFavorite.BackColor = Color.Gold;
                    btnFavorite.ForeColor = Color.White;
                }
                else
                {
                    btnFavorite.BackColor = Color.White;
                    btnFavorite.ForeColor = Color.Black;
                }
                foreach (var row in result)
                {
                    lblItemName.Text = (string)row["ItemName"];
                    lblItemDescription.Text = (string)row["ItemDescription"];
                    lblRetailPrice.Text = (Convert.ToDecimal(row["RetailPrice"])).ToString("C");
                    lblTotalPrice.Text = (Convert.ToDecimal(row["RetailPrice"])).ToString("C");
                    cbxQuantity.Items.Clear();
                    if (Convert.ToInt32(row["Quantity"]) < 1)
                    {
                        btnAdd.Enabled = false;
                    }
                    else
                    {
                        for (int i = 1; i <= Convert.ToInt32(row["Quantity"]); i++)
                        {
                            cbxQuantity.Items.Add(i.ToString());
                        }
                        cbxQuantity.SelectedIndex = 0;
                        btnAdd.Enabled = true;
                    }
                    if (row["ItemImage"] != DBNull.Value)
                    {
                        Thread renderer = new Thread(() => LoadImage(row));
                        renderer.Start();

                        //using (MemoryStream ms = new MemoryStream((byte[])row["ItemImage"]))
                        //{
                        //    Image image = Image.FromStream(ms);
                        //    pbxItem.Image = image;
                        //}
                    }
                    else
                    {
                        pbxItem.Image = Resources.iconNormal;
                    }
                }
                if (frmCart.InventoryIDs.Count < 1)
                {
                    lblCartQty.Text = "0";
                }
                else
                {
                    for (int i = 0; i < frmCart.InventoryIDs.Count; i++)
                    {
                        if (frmCart.InventoryIDs[i] == id)
                        {
                            lblCartQty.Text = frmCart.Quantities[i].ToString();
                            btnRemove.Enabled = true;
                            break;
                        }
                        if (i == frmCart.InventoryIDs.Count - 1)
                        {
                            lblCartQty.Text = "0";
                            btnRemove.Enabled = false;
                        }
                    }
                }
            }
            else
            {
                lblItemName.Text = "Select an item from the grid above ▲";
                lblItemDescription.Text = "...and see more details here.";
                lblRetailPrice.Text = "$0.00";
                cbxQuantity.Items.Clear();
                lblTotalPrice.Text = "$0.00";
                lblCartQty.Text = "";
                pbxItem.Image = Resources.iconNormal;
                btnAdd.Enabled = false;
                btnRemove.Enabled = false;
                btnFavorite.Enabled = false;
                btnFavorite.BackColor = Color.White;
                btnFavorite.ForeColor = Color.Black;
            }
        }

        private void cbxQuantity_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblTotalPrice.Text = (Convert.ToInt32(cbxQuantity.SelectedItem) * Convert.ToDecimal(lblRetailPrice.Text.Substring(1))).ToString("C");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvItems.SelectedRows[0].Cells["InventoryID"].Value);
            int qty = Convert.ToInt32(cbxQuantity.SelectedItem);

            if (frmCart.InventoryIDs.Count < 1)
            {
                frmCart.InventoryIDs.Add(id);
                frmCart.Quantities.Add(qty);
            }
            else
            {
                for (int i = 0; i < frmCart.InventoryIDs.Count; i++)
                {
                    if (frmCart.InventoryIDs[i] == id)
                    {
                        frmCart.Quantities[i] += qty;
                        break;
                    }
                    if (i == frmCart.InventoryIDs.Count - 1)
                    {
                        frmCart.InventoryIDs.Add(id);
                        frmCart.Quantities.Add(qty);
                        break;
                    }
                }
            }

            DataRow[] result = clsSQL.DataTable.Select("InventoryID = " + id);
            result[0]["Quantity"] = Convert.ToInt32(result[0]["Quantity"]) - qty;
            cbxQuantity.Items.Clear();
            if (Convert.ToInt32(result[0]["Quantity"]) < 1)
            {
                btnAdd.Enabled = false;
            }
            else
            {
                for (int i = 1; i <= Convert.ToInt32(result[0]["Quantity"]); i++)
                {
                    cbxQuantity.Items.Add(i.ToString());
                }
                cbxQuantity.SelectedIndex = 0;
                btnAdd.Enabled = true;
            }

            for (int i = 0; i < frmCart.InventoryIDs.Count; i++)
            {
                if (frmCart.InventoryIDs[i] == id)
                {
                    lblCartQty.Text = frmCart.Quantities[i].ToString();
                    break;
                }
                if (i == frmCart.InventoryIDs.Count - 1)
                {
                    lblCartQty.Text = "0";
                }
            }

            int cartItems = 0;
            for (int i = 0; i < frmCart.Quantities.Count; i++)
            {
                cartItems += frmCart.Quantities[i];
            }
            lblCartItems.Text = cartItems.ToString();

            btnRemove.Enabled = true;
            btnCart.Enabled = true;

            DataGridViewRow row = dgvItems.SelectedRows[0];
            //row.DefaultCellStyle.BackColor = Color.Gold;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvItems.SelectedRows[0].Cells["InventoryID"].Value);

            for (int i = 0; i < frmCart.InventoryIDs.Count; i++)
            {
                if (frmCart.InventoryIDs[i] == id)
                {
                    DataRow[] result = clsSQL.DataTable.Select("InventoryID = " + id);
                    result[0]["Quantity"] = Convert.ToInt32(result[0]["Quantity"]) + frmCart.Quantities[i];
                    cbxQuantity.Items.Clear();
                    if (Convert.ToInt32(result[0]["Quantity"]) < 1)
                    {
                        btnAdd.Enabled = false;
                    }
                    else
                    {
                        for (int j = 1; j <= Convert.ToInt32(result[0]["Quantity"]); j++)
                        {
                            cbxQuantity.Items.Add(j.ToString());
                        }
                        cbxQuantity.SelectedIndex = 0;
                        btnAdd.Enabled = true;
                    }
                    frmCart.InventoryIDs.RemoveAt(i);
                    frmCart.Quantities.RemoveAt(i);
                    break;
                }
            }

            lblCartQty.Text = "0";
            btnRemove.Enabled = false;

            if (frmCart.InventoryIDs.Count < 1)
            {
                lblCartItems.Text = "0";
                btnCart.Enabled = false;
            }
            else
            {
                int cartItems = 0;
                for (int i = 0; i < frmCart.Quantities.Count; i++)
                {
                    cartItems += frmCart.Quantities[i];
                }
                lblCartItems.Text = cartItems.ToString();
            }
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            dgvItems.ClearSelection();
            frmCart frmCart = new frmCart(this, personID);
            frmCart.ShowDialog();
        }

        public void ReloadCartItems()
        {
            if (frmCart.InventoryIDs.Count < 1)
            {
                lblCartItems.Text = "0";
                btnCart.Enabled = false;
            }
            else
            {
                int cartItems = 0;
                for (int i = 0; i < frmCart.Quantities.Count; i++)
                {
                    cartItems += frmCart.Quantities[i];
                }
                lblCartItems.Text = cartItems.ToString();
            }
        }

        public void ResetShop()
        {
            clsSQL.GetCustomerFavorites(personID, ref favorites);
            clsSQL.GetCustomerInventory(dgvItems, clbCategories, this);
            MarkCustomerFavorites();
            dgvItems.ClearSelection();
            ReloadCartItems();
            tbxSearch_KeyUp(null, null);
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, hlpHelp.HelpNamespace, HelpNavigator.Topic, "Topic4_Shop.htm");
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            if (!favoritesShown)
            {
                if (favorites.Count > 0)
                {
                    favoritesFilter = new StringBuilder(" And (InventoryID = 0");
                    foreach (int inventoryID in favorites)
                    {
                        favoritesFilter.Append(" OR InventoryID = " + inventoryID);
                    }
                    favoritesFilter.Append(")");

                    (dgvItems.DataSource as DataTable).DefaultView.RowFilter = (dgvItems.DataSource as DataTable).DefaultView.RowFilter + favoritesFilter;
                    MarkCustomerFavorites();
                    dgvItems.ClearSelection();

                    btnFavorites.Text = "View Full Inventory";
                    favoritesShown = true;
                }
                else
                {
                    MessageBox.Show("You have no favorites.");
                }
            }
            else
            {
                btnFavorites.Text = "View Favorites";
                favoritesShown = false;

                tbxSearch_KeyUp(null, null);
            }

        }

        private void btnFavorite_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvItems.SelectedRows[0].Cells["InventoryID"].Value);
            if (favorites.Contains(id)) // is currently favorite
            {
                if (clsSQL.RemoveFavorite(personID, id)) // if true it means db action succeeded
                {
                    clsSQL.GetCustomerFavorites(personID, ref favorites);
                    //MarkCustomerFavorites();
                    foreach (DataGridViewRow row in dgvItems.Rows)
                    {
                        if (Convert.ToInt32(row.Cells["InventoryID"].Value) == id)
                        {
                            row.DefaultCellStyle.BackColor = Color.White;
                            break;
                        }
                    }
                    btnFavorite.BackColor = Color.White;
                    btnFavorite.ForeColor = Color.Black;

                    if (favoritesShown)
                    {
                        if (favorites.Count > 0)
                        {
                            favoritesFilter = new StringBuilder(" And (InventoryID = 0");
                            foreach (int inventoryID in favorites)
                            {
                                favoritesFilter.Append(" OR InventoryID = " + inventoryID);
                            }
                            favoritesFilter.Append(")");

                            (dgvItems.DataSource as DataTable).DefaultView.RowFilter = (dgvItems.DataSource as DataTable).DefaultView.RowFilter + favoritesFilter;
                            MarkCustomerFavorites();
                            dgvItems.ClearSelection();
                        }
                        else
                        {
                            MessageBox.Show("You have no favorites.");
                            btnFavorites_Click(null, null);
                        }
                    }
                }
            }
            else // is not a favorite
            {
                if (clsSQL.AddFavorite(personID, id))
                {
                    clsSQL.GetCustomerFavorites(personID, ref favorites);
                    MarkCustomerFavorites();
                    btnFavorite.BackColor = Color.Gold;
                    btnFavorite.ForeColor = Color.White;
                }
            }
        }

        private void LoadImage(DataRow row)
        {
            using (MemoryStream ms = new MemoryStream((byte[])row["ItemImage"]))
            {
                Image image = Image.FromStream(ms);
                pbxItem.Image = image;
                if (dgvItems.SelectedRows.Count <= 0)
                {
                    pbxItem.Image = Resources.iconNormal;
                }
                Debug.WriteLine("Renderer thread finished.");
            }
        }
    }
}
