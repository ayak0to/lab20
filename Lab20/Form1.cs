using System.Drawing.Text;

namespace Lab20
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try 
            {
                MyDate d1 = new MyDate(
                    int.Parse(textBox1.Text),
                    int.Parse(textBox2.Text),
                    int.Parse(textBox3.Text)
                );
                
                MyDate d2 = new MyDate(
                    int.Parse(textBox4.Text),
                    int.Parse(textBox5.Text),
                    int.Parse(textBox6.Text)
                );

                int result = DateCalculator.GetDaysDifference(d1, d2);

                labelResult.Text = $"Difference in days: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }

        }
    }
}
