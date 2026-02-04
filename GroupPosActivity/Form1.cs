using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace GroupPosActivity
{
    public partial class Form1 : Form
    {
        int burgerCount = 0;
        public Form1()
        {
            InitializeComponent();

            pictureBox3.Cursor = Cursors.Hand;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            burgerCount++;
            MessageBox.Show("Done buying");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            pictureBox3.Image = Properties.Resources.hover_image;
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {

        }
    }
}
