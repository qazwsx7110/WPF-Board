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
using Board.Repositorys;
using Board.ViewModels;
using System.IO;
using Board.Controllers;
using Board.ViewModels;
using Board.Models;

namespace Board.Views
{
    
    public partial class MemberListView : UserControl
    {
        private MemberListViewModel memberListViewModel;

        public MemberListView(Member user, ContentViewModel contentviewmodel)
        {
            InitializeComponent();

            memberListViewModel = new MemberListViewModel(user,contentviewmodel);

            this.DataContext = memberListViewModel;
        }


        //작성글로 이동
        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var dataGrid = sender as DataGrid;

            if (dataGrid.SelectedItem is WrittenPostViewModel selectedNotice)
            {

                memberListViewModel.GoSelectWrittenPost(dataGrid.SelectedItem);

            }
        }
    }
}
