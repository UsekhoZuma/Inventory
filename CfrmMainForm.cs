

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SemesterTest2;

namespace SemesterTest2
{
    public partial class CfrmMainForm : Form
    {
        public CfrmMainForm()
        {
            // Provided
            InitializeComponent();
            grpBook.Enabled = true;
            grpDvd.Enabled = false;
            grpEBook.Enabled = false;
        }
        // Provided
        private void radBook_CheckedChanged(object sender, EventArgs e)
        {
            grpBook.Enabled = true;
            grpDvd.Enabled = false;
            grpEBook.Enabled = false;
        }
        // Provided
        private void radDvd_CheckedChanged(object sender, EventArgs e)
        {
            grpBook.Enabled = false;
            grpDvd.Enabled = true;
            grpEBook.Enabled = false;
        }
        // Provided
        private void radEBook_CheckedChanged(object sender, EventArgs e)
        {
            grpBook.Enabled = false;
            grpDvd.Enabled = false;
            grpEBook.Enabled = true;
        }
        // Provided
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            if (cmbYear.Items.Count > 0)
            {
                cmbYear.SelectedIndex = cmbYear.Items.Count - 1;
            }
            nudPages.Value = Math.Max(1, (int)nudPages.Minimum);
            txtRegion.Clear();
            txtFormat.Clear();

            radBook.Checked = true;  
            lstItems.ClearSelected(); 
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (radBook.Checked)
            {
                CItem item = new CBook(txtTitle.Text, txtAuthor.Text, (int)cmbYear.SelectedValue, (int)nudPages.Value, ItemType.Book);
                CItem.AllItems.Add(item);
                lstItems.Items.Add(item);


                lblCount.Text = $"Total: {CItem.Count}";
            }
            else if (radDvd.Checked)
            {
                CItem item = new CDvd(ItemType.Book, txtTitle.Text, txtAuthor.Text, (int)cmbYear.SelectedItem, txtRegion.Text);

                CItem.AllItems.Add(item);
                lstItems.Items.Add(item);


                lblCount.Text = $"Total: {CItem.Count}";
            }
            else if (radEBook.Checked)
            {
                CItem item = new CEbook(ItemType.Book, txtTitle.Text, txtAuthor.Text, (int)cmbYear.SelectedItem, txtFormat.Text);
                CItem.AllItems.Add(item);
                lstItems.Items.Add(item);

                lblCount.Text = $"Total: {CItem.Count}";
            }
        }

        private void btnDisplayInfo_Click(object sender, EventArgs e)
        {
            int selecteditem = lstItems.SelectedIndex;
            CItem.AllItems[selecteditem].Describe();
        }
    }
}
