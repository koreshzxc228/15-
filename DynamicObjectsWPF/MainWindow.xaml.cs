using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace DynamicObjectsWPF
{
    public partial class MainWindow : Window
    {
        private Random random = new Random();
        private SolidColorBrush[] colors;

        public MainWindow()
        {
            InitializeComponent();
            InitializeColors();
        }

        private void InitializeColors()
        {
            colors = new SolidColorBrush[]
            {
                Brushes.Red,
                Brushes.Blue,
                Brushes.Green,
                Brushes.Yellow,
                Brushes.Orange,
                Brushes.Purple,
                Brushes.Pink
            };
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point clickPosition = e.GetPosition(Task1Area);

            Button newButton = new Button
            {
                Content = "Кнопка",
                Width = 100,
                Height = 40,
                Background = colors[random.Next(colors.Length)],
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold
            };

            Canvas.SetLeft(newButton, clickPosition.X - 50); 
            Canvas.SetTop(newButton, clickPosition.Y - 20);  

            if (Task1Area.Child is Canvas canvas)
            {
                canvas.Children.Add(newButton);
            }
            else
            {

                Canvas canvasContainer = new Canvas();
                canvasContainer.Children.Add(newButton);
                Task1Area.Child = canvasContainer;
            }
        }
    }
}