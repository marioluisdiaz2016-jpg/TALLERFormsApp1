namespace TALLERFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void CalcularResultado()

        {

            try

            {

                string expresion = label1.Text.Replace("x", "*");

                var resultado = new System.Data.DataTable().Compute(expresion, null);

                label1.Text = resultado.ToString();

            }

            catch

            {

                label1.Text = "Error";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = label1.Text + "2";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = label1.Text + "1";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text = label1.Text + "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label1.Text = label1.Text + "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            label1.Text = label1.Text + "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            label1.Text = label1.Text + "6";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            label1.Text = label1.Text + "7";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            label1.Text = label1.Text + "8";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            label1.Text = label1.Text + "9";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            label1.Text = label1.Text + "0";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            label1.Text = label1.Text + "+";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            label1.Text = label1.Text + "-";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            label1.Text = label1.Text + "*";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            label1.Text = label1.Text + "/";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (label1.Text.Length > 0)

            {

                label1.Text = label1.Text.Substring(0, label1.Text.Length - 1);

            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {
            CalcularResultado();
        }
    }
}
