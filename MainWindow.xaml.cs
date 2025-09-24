using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LibMatr;
using LibMatr_12;
using WpfLibraryDatagrid2;

namespace Практическая_работа__2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        int[,] matr; 

        private void Exit_clcik(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void About_click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Практическая работа №2, вариант №12. Найти минимальный элемент из максимальных элементов столбцов матрицы. Бадайкин Артём ИСП-31 16.09.2025");
        }

        private void change_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            int indexColumn = e.Column.DisplayIndex;
            int indexRow = e.Row.GetIndex();
            matr[indexRow, indexColumn] = Convert.ToInt32(((TextBox)e.EditingElement).Text);
        }

        private void Fill_click(object sender, RoutedEventArgs e)
        {
            Random rand= new Random();
            int Dn, Lh1, Lh2;
            Dn = rand.Next(0, 100);
            Lh1 = rand.Next(0, 20);
            Lh2 = rand.Next(0, 20);
            CountClass.Fill(ref matr, Dn, Lh1, Lh2);
            DataGrid.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;
        }

        private void Count_click(object sender, RoutedEventArgs e)
        {
            if (matr != null)
            {
                tb_Rez.Text = CountClass.SearchInMatr(matr).ToString();
            }
            else MessageBox.Show("Матрица не заполнена");
        }

        private void Save_click(object sender, RoutedEventArgs e)
        {
            FileClass.Save(matr);
        }

        private void Open_click(object sender, RoutedEventArgs e)
        {
            FileClass.Open(ref matr);
            DataGrid.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;
        }

        private void Clear_click(object sender, RoutedEventArgs e)
        {
            DataGrid.ItemsSource = null;
            matr = null;
        }

        private void Fill2_click(object sender, RoutedEventArgs e)
        {
            Random rand = new Random();
            int Dn, Lh1, Lh2;
            Dn = rand.Next(0, 100);
            bool f1, f2;
            f1 = Int32.TryParse(tb_Row.Text, out Lh1);
            f2 = Int32.TryParse(tb_Column.Text, out Lh2);
            if (f1 == true && f2 == true)
            {
                CountClass.Fill(ref matr, Dn, Lh1, Lh2);
            }
            DataGrid.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;
        }
    }
}