namespace Inventario
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (textUser.Text == "hermelinda" && TextClave.Text == "7")
            {
                this.Hide();
                Form2 app = new Form2();
            }
            else
            {
                MessageBox.Show("Datos Incorrectos");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
