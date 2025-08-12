using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

namespace SnakeGame
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const int SnakeSquareSize = 20;
        private readonly SolidColorBrush _snakeColor = Brushes.Green;
        private readonly SolidColorBrush _diamondColor = Brushes.Red;

        private Rectangle _snakeHead;
        private Point _diamondPosition;

        private static readonly Random ramdomPositionDiamond = new Random();

        public MainWindow()
        {
            InitializeComponent();
            GameCanvas.Loaded += GameCanvas_Loaded;
        }

        private void GameCanvas_Loaded(object sender, RoutedEventArgs e)
        {
            _snakeHead = CreateSnakeSegment(new Point(5, 5));
            GameCanvas.Children.Add(_snakeHead);

            PlaceDiamond();
        }

        private void PlaceDiamond()
        {
            int maxX = (int)(GameCanvas.ActualHeight / SnakeSquareSize);
            int maxY = (int)(GameCanvas.ActualHeight / SnakeSquareSize);

            int diamondX = ramdomPositionDiamond.Next(0, maxX);
            int diamondY = ramdomPositionDiamond.Next(0, maxY);

            _diamondPosition = new Point(diamondX, diamondY);

            Image diamondImg = new Image { 
                Width = SnakeSquareSize, Height = SnakeSquareSize,
                Source = new BitmapImage(new Uri("D:\\c# projects\\MyProjectsC#\\2\\SnakeGame\\SnakeGame\\SnakeGame\\img\\diamond.png"))
            };

            Canvas.SetLeft(diamondImg, diamondX * SnakeSquareSize);
            Canvas.SetTop(diamondImg, diamondY * SnakeSquareSize);

            GameCanvas.Children.Add(diamondImg);
        }

        private Rectangle CreateSnakeSegment(Point position)
        {
            Rectangle rectangle = new Rectangle
            {
                Width = SnakeSquareSize, Height = SnakeSquareSize,
                Fill = _snakeColor
            };

            Canvas.SetLeft(rectangle, position.X * SnakeSquareSize);
            Canvas.SetTop(rectangle, position.Y * SnakeSquareSize);

            return rectangle;
        }
    }
}
