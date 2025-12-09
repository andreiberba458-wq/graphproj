using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace graphmap
{
    using System;
    using System.Windows.Forms;

    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            string location = locationTextBox.Text;

            if (!string.IsNullOrWhiteSpace(location))
            {
                // Opens the MapForm, passing the text from locationTextBox
                MapForm mapWindow = new MapForm(location);
                mapWindow.Show();
            }
            else
            {
                MessageBox.Show("Please enter a location to search.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void searchButton_Click_1(object sender, EventArgs e)
        {
            string location = locationTextBox.Text;

            if (!string.IsNullOrWhiteSpace(location))
            {
                // Opens the MapForm, passing the text from locationTextBox
                MapForm mapWindow = new MapForm(location);
                mapWindow.Show();
            }
            else
            {
                MessageBox.Show("Please enter a location to search.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
