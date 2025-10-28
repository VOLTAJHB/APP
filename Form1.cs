namespace HelloWorldWinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Show Hello World message box when form loads
            this.Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            MessageBox.Show("Hello World", "Greeting", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
