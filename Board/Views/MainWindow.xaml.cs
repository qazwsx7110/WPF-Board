using Board.Repositorys;
using Board.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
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


namespace Board.Views
{
   
    public partial class MainWindow : Window
    {
        private MainWindowViewModel mainWindowViewModel;

        public MainWindow()
        {
           
            InitializeComponent();

            mainWindowViewModel= new MainWindowViewModel();

            this.DataContext = mainWindowViewModel;

        }

        //로그인
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string userId = IdTextBox.Text;
            string passWord = PassWordTextBox.Password;

            mainWindowViewModel.Login(this,userId, passWord);

        }
    }
}
