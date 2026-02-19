namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Form2 form2 = new Form2();
            form2.SomethingHappened += this.SomethingHappened;
            form2.Show();
        }

        private void SomethingHappened(object sender, EventArgs e)
        {
            MessageBox.Show("Form2 triggered an event!");
        }
    }
}
