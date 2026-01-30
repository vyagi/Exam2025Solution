using System.Runtime.InteropServices;

namespace InvoiceManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var path = textBox1.Text;

            if (!File.Exists(path))
            {
                MessageBox.Show("The file does not exist");
                return;
            }
            var lines = File.ReadAllLines(path).Skip(1);

            var dates = new List<DateTime>();
            var amounts = new List<decimal>();

            foreach (var line in lines)
            { 
                var split = line.Split('\t');
                dates.Add(DateTime.Parse(split[0]));
                amounts.Add(decimal.Parse(split[1]));
            }

            var totalDates = dates.Distinct().Count();
            var totalAmount = amounts.Sum();

            var weekDays = dates.Select(x => x.DayOfWeek).Distinct();

            var monthSummary = dates.GroupBy(x => x.Month)
                .Select(x => $"{GetMonthName(x.Key)} - {x.Count()}");

            var output = $"Total dates: {totalDates}, total amount: {totalAmount}\r\n";
            output += $"Invoice days: {string.Join(",", weekDays)}\r\n";
            output += $"Payments by month: {string.Join(",", monthSummary)}";

            textBox2.Text = output;
        }
        private string GetMonthName(int month) => month switch
        {
            1 => "January",
            2 => "February",
            3 => "March",
            4 => "April",
            5 => "May",
            6 => "June",
            7 => "July",
            8 => "August",
            9 => "September",
            10 => "October",
            11 => "November",
            _ => "December"
        };
    }

}
