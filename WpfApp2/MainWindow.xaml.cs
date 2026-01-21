using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        Dictionary<int, int[]> a = new Dictionary<int, int[]>();
        List<int> b = new List<int>();
        List<UIElement> c = new List<UIElement>();


        public MainWindow()
        {
            InitializeComponent();
            a.Add(0, [0, 0]);
            a.Add(1, [0, 1]);
            a.Add(2, [1, 1]);
            a.Add(3, [1, 0]);
            c.AddRange(img1, img2, img3, img4);
            ABC();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void ABC()
        {
            b.Clear();
            int j = 0;
            while (!(b.Count() == 4))
            {
                int i = new Random().Next(4);
                if (!b.Contains(i))
                {
                    Grid.SetRow(c[j], a[i][0]);
                    Grid.SetColumn(c[j], a[i][1]);
                    b.Add(i);
                    j++;
                }
            }
        }

        //private void MoveLeft(object sender, RoutedEventArgs e)
        //{
        //    var l1 = c.FirstOrDefault(s => Grid.GetRow(s) == 0 && Grid.GetColumn(s) == 0);
        //    var l2 = c.FirstOrDefault(s => Grid.GetRow(s) == 0 && Grid.GetColumn(s) == 1);
        //    Grid.SetColumn(l2,0);
        //    Grid.SetColumn(l1,1);
        //}
        //private void MoveRight(object sender, RoutedEventArgs e)
        //{
        //    var l1 = c.FirstOrDefault(s => Grid.GetRow(s) == 1 && Grid.GetColumn(s) == 0);
        //    var l2 = c.FirstOrDefault(s => Grid.GetRow(s) == 1 && Grid.GetColumn(s) == 1);
        //    Grid.SetColumn(l2, 0);
        //    Grid.SetColumn(l1, 1);
        //}
        //private void MoveUp(object sender, RoutedEventArgs e)
        //{
        //    var l1 = c.FirstOrDefault(s => Grid.GetRow(s) == 0 && Grid.GetColumn(s) == 0);
        //    var l2 = c.FirstOrDefault(s => Grid.GetRow(s) == 1 && Grid.GetColumn(s) == 0);
        //    Grid.SetRow(l2, 0);
        //    Grid.SetRow(l1, 1);
        //}
        //private void MoveDown(object sender, RoutedEventArgs e)
        //{
        //    var l1 = c.FirstOrDefault(s => Grid.GetRow(s) == 0 && Grid.GetColumn(s) == 1);
        //    var l2 = c.FirstOrDefault(s => Grid.GetRow(s) == 1 && Grid.GetColumn(s) == 1);
        //    Grid.SetRow(l2, 0);
        //    Grid.SetRow(l1, 1);
        //}



        private void Run(object sender, RoutedEventArgs e)
        {
            ABC();
        }

        private void Check(object sender, RoutedEventArgs e)
        {
            CheckGirlValidParts();
        }

        int camshot = 0;
        private void CheckGirlValidParts()
        {
            if (Grid.GetRow(img1) == 0 && Grid.GetColumn(img1) == 0 && Grid.GetRow(img2) == 0 && Grid.GetColumn(img2) == 1 && Grid.GetRow(img3) == 1 && Grid.GetColumn(img3) == 0)
            {
                MessageBox.Show("Девочка склеена!!!!");
            }
            else
            {
                camshot++;
                if (camshot == 3)
                {
                    //btn1.IsEnabled = false;
                    MessageBox.Show("Вас поймали(");
                    Application.Current.Shutdown();
                }
            }
        }

        Image i1;
        int row = -1, col = -1;
        private void GirlCut(object sender, MouseButtonEventArgs e)
        {
            if (row == -1)
            {
                i1 = (Image)sender;
                row = Grid.GetRow(i1);
                col = Grid.GetColumn(i1);
            }
            else
            {
                var i2 = (Image)sender;

                Grid.SetColumn(i1, Grid.GetColumn(i2));
                Grid.SetRow(i1, Grid.GetRow(i2));

                Grid.SetColumn(i2, col);
                Grid.SetRow(i2, row);
                row = -1;
                col = -1;
            }
        }
    }
}