using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SummitSportsApp.Utils;

namespace SummitSportsApp
{
    public partial class frmCheckout : Form
    {
        Form parentForm;

        public frmCheckout(Form parentForm)
        {
            InitializeComponent();
            this.parentForm = parentForm;
        }

        private void tbxCard_KeyPress(object sender, KeyPressEventArgs e)
        {
            lblError.Text = "";
            clsValidation.ValidateCard(e);
        }

        private void tbxCard_KeyUp(object sender, KeyEventArgs e)
        {
            clsValidation.FormatCard(sender);
            clsValidation.ValidateCardFormat(sender, lblCard);
        }

        private void tbxCCV_KeyPress(object sender, KeyPressEventArgs e)
        {
            lblError.Text = "";
            clsValidation.ValidateCCV(e);
        }

        private void tbxCCV_KeyUp(object sender, KeyEventArgs e)
        {
            clsValidation.ValidateCCVFormat(sender, lblCCV);
        }

        private void tbxDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            lblError.Text = "";
            clsValidation.ValidateDate(e);
        }

        private void tbxDate_KeyUp(object sender, KeyEventArgs e)
        {
            clsValidation.FormatDate(sender);
            clsValidation.ValidateDateFormat(sender, lblDate);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (clsValidation.ValidateCheckout(tbxCard.Text, tbxCCV.Text, tbxDate.Text, lblError))
            {
                if (parentForm is frmCart)
                {
                    ((frmCart)parentForm).CreateOrder(tbxCard.Text, tbxCCV.Text, tbxDate.Text);
                }
                else
                {
                    ((frmPOSCart)parentForm).CreateOrder(tbxCard.Text, tbxCCV.Text, tbxDate.Text);
                }
                this.Close();
            }
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, hlpHelp.HelpNamespace, HelpNavigator.Topic, "Topic6_Payment.htm");
        }
    }
}
