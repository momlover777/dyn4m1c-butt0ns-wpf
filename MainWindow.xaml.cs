using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DynamicButtons
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MainCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Point position = e.GetPosition(MainCanvas);

            Button button = new Button();

            button.Width = 130;
            button.Height = 40;

            Canvas.SetLeft(button, position.X);
            Canvas.SetTop(button, position.Y);

            button.Content = $"X: {position.X:F0}, Y: {position.Y:F0}";

            button.Background = Brushes.LightBlue;
            button.FontSize = 14;

            MainCanvas.Children.Add(button);
        }
    }
}