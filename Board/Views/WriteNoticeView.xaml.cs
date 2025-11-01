using Board.Models;
using Board.ViewModels;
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

namespace Board.Views
{
   
    public partial class WriteNoticeView : UserControl
    {
        public WriteNoticeView(Member user, ContentViewModel contentviewmodel)
        {
            InitializeComponent();

            WriteNoticeViewModel writeNoticeViewModel = new WriteNoticeViewModel(user, contentviewmodel);

            this.DataContext = writeNoticeViewModel;

        }
    }
}
