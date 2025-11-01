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
using System.Windows.Shapes;
using Board.Models;
using Board.ViewModels;

namespace Board.Views
{

    public partial class ContectWindow : Window
    {
        public ContectWindow(Member member)
        {
            InitializeComponent();

            //내용 viewmodel
            ContentViewModel contentViewModel = new ContentViewModel(member);

            this.DataContext = contentViewModel;

            var memberViewModel = this.DataContext as ContentViewModel;

            string name = memberViewModel.user.Account;

            //일반사용자일시 멤버관리 항목 표시안함
            if (name.Equals("일반 사용자"))
            {
                MemberMagerButton.Visibility = Visibility.Collapsed;
            }

        }

    }
}
