using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TriangleTest
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void hide_interface()
        {
            main_title.Visibility = Visibility.Collapsed;
            fstside.Visibility = Visibility.Collapsed;
            sndside.Visibility = Visibility.Collapsed;
            trdside.Visibility = Visibility.Collapsed;
            check_bttn.Visibility = Visibility.Collapsed;
            reset_bttn.IsEnabled = true;
            reset_bttn.Visibility = Visibility.Visible;
            result.Visibility = Visibility.Visible;
        }

        private void check_bttn_Click(object sender, RoutedEventArgs e)
        {
            int a, b, c;
            a = int.Parse(fstside.Text);
            b = int.Parse(sndside.Text);
            c = int.Parse(trdside.Text);

            if ((a + b) <= c | (b + c) <= a | (a + c) <= b)
            {
                hide_interface();
                result.Text = "Такого треугольника не существует";
            }
            else if (a == b & b == c)
            {
                hide_interface();
                result.Text = "Треугольник равносторонний";
            }
            else if (a == b | b == c | a == c)
            {
                hide_interface();
                result.Text = "Треугольник равнобедренный";
            }
            else
            {
                hide_interface() ;
                result.Text = "Треугольник разносторонний";
            }
        }

        private void reset_bttn_Click(object sender, RoutedEventArgs e)
        {
            main_title.Visibility = Visibility.Visible;
            fstside.Visibility = Visibility.Visible;
            sndside.Visibility = Visibility.Visible;
            trdside.Visibility = Visibility.Visible;
            check_bttn.Visibility = Visibility.Visible;
            result.Visibility= Visibility.Collapsed;
            reset_bttn.Visibility = Visibility.Collapsed;
            reset_bttn.IsEnabled = false;
            fstside.Text = string.Empty; sndside.Text = string.Empty; trdside.Text = string.Empty;
        }

        private void txtinpt(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void txtkdwn(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space) e.Handled = true;
            if (e.Key == Key.V && Keyboard.Modifiers == ModifierKeys.Control)
            {
                string clipboardText = Clipboard.GetText();
                if (!Regex.IsMatch(clipboardText, "^[0-9]+$"))
                    e.Handled = true;
            }
        }
    }
}
