using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp4

{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            int[,] F = new int[7, 7];
            Random rand = new Random();
            DataTable dt = new DataTable();

            for (int j = 0; j < 7; j++)
            {
                dt.Columns.Add($"Ст{j + 1}", typeof(int));
            }

            for (int i = 0; i < 7; i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < 7; j++)
                {
                    F[i, j] = rand.Next(-50, 51);
                    row[j] = F[i, j];
                }
                dt.Rows.Add(row);
            }

            dataGrid1.ItemsSource = dt.DefaultView;

            string res = "";
            for (int j = 0; j < 7; j++)
            {
                int min = F[0, j];
                for (int i = 1; i < 7; i++)
                {
                    if (F[i, j] < min)
                    {
                        min = F[i, j];
                    }
                }
                res += $"Ст{j + 1}: {min};  ";
            }

            textBox1.Text = res;
        }
    }
}
