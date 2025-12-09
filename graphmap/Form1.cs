namespace graphmap
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Proceed_Click(object sender, EventArgs e)
        {
            // 1. Create an instance of Form2
            Form2 newForm = new Form2();

            // 2. Display Form2
            newForm.Show();

            // 3. Hide the current form (Form1)
            this.Hide();
        }
    }
}
