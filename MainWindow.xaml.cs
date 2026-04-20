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

namespace janken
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

        private void RockButton_Click(object sender, RoutedEventArgs e)
        {
            play(0); // グー
        }

        private void ScissorsButton_Click(object sender, RoutedEventArgs e)
        {
           play(1); // チョキ
        }

        private void PaperButton_Click(object sender, RoutedEventArgs e)
        {
          play(2); // パー
        }
        void play(int playerChoice)
        {
            // 0: グー, 1: チョキ, 2: パー
            int computerChoice = new Random().Next(0, 3);
            string[] choices = { "グー", "チョキ", "パー" };
            string result;
            if (playerChoice == computerChoice)
            {
                result = "引き分け";
            }
            else if ((playerChoice == 0 && computerChoice == 1) ||
                     (playerChoice == 1 && computerChoice == 2) ||
                     (playerChoice == 2 && computerChoice == 0))
            {
                result = "あなたの勝ち";
            }
            else
            {
                result = "コンピュータの勝ち";
            }
            ResultTextBlock.Text = $"あなた: {choices[playerChoice]}, コンピュータ: {choices[computerChoice]} - {result}";
        }
    }
}