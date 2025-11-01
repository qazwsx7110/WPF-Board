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
using Board.Models;
using Board.Repositorys;
using Board.ViewModels;
using System.IO;

namespace Board.Views
{
   
    public partial class MainBoardView : UserControl
    {
        private MainBoardViewModel mainBoardViewModel;

        public MainBoardView(ContentViewModel contentViewModel)
        {
            InitializeComponent();

            mainBoardViewModel = new MainBoardViewModel("title", "", "ASC", "writedate", contentViewModel);

            this.DataContext = mainBoardViewModel;
        }

        //게시글로 이동
        private void GoPost(object sender, RoutedPropertyChangedEventArgs<object> e)
        {

            mainBoardViewModel.GoPost(e.NewValue);
           
        }

        //공지사항글로 이동
        private void NoticeBoard_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var dataGrid = sender as DataGrid;

            if (dataGrid.SelectedItem is NoticeViewModel selectedNotice)
            {

            mainBoardViewModel.GoNotice(dataGrid.SelectedItem);
               
            }
           
        }
    }
}
