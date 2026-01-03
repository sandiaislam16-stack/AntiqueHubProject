using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cproject
{
    public partial class BuyerForm : Form
    {
        public BuyerForm()
        {
            InitializeComponent();
        }
            void LoadItems(string category)
            {
                dataGridViewItems.Rows.Clear();
                dataGridViewItems.Columns.Clear();

                dataGridViewItems.Columns.Add("id", "ID");
                dataGridViewItems.Columns.Add("name", "Item Name");
                dataGridViewItems.Columns.Add("price", "Price");
                dataGridViewItems.Columns.Add("category", "Category");

                // Dummy data
                if (category == "All" || category == "Bag")
                    dataGridViewItems.Rows.Add(1, "Side Bag", 1200, "Bag");

                if (category == "All" || category == "Dress")
                    dataGridViewItems.Rows.Add(2, "Kurti", 1800, "Dress");
            }
        

        private void BuyerForm_Load(object sender, EventArgs e)
        {
            cmbCategory.Items.Add("All");
            cmbCategory.Items.Add("Bag");
            cmbCategory.Items.Add("Dress");
            cmbCategory.Items.Add("Shoes");

            cmbCategory.SelectedIndex = 0;
            LoadItems("All");
   
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadItems(cmbCategory.SelectedItem.ToString());
        }
    }
}
