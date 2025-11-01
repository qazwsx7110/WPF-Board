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
using Board.ViewModels;
using Board.Repositorys;
using System.Collections.ObjectModel;
using Microsoft.Win32;
using Board.Models;

namespace Board.Views
{
    
    public partial class WritePostBoardView : UserControl
    {

        public WritePostBoardView(Member user, ContentViewModel contentviewmodel)
        {
            InitializeComponent();

            WritePostBoardViewModel writePostBoardViewModel = new WritePostBoardViewModel(user, contentviewmodel);

            this.DataContext = writePostBoardViewModel;

        }

    }
}
