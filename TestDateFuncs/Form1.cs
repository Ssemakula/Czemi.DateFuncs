using Czemi.DateFuncs;

namespace TestDateFuncs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            DateRange range = Czemi.DateFuncs.DateFunc.GetWeekRange(dateTimePicker1.Value);
            textBox1.Text = $"Start: {range.Start.ToString("yyyy-MM-dd")}\r\nEnd: {range.End.ToString("yyyy-MM-dd")}";
            range = DateFunc.GetQuarterRange(dateTimePicker1.Value);
            textBox2.Text = $"Start: {range.Start.ToString("yyyy-MM-dd")}\r\nEnd: {range.End.ToString("yyyy-MM-dd")}";
        }
    }
}