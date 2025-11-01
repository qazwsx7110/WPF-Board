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
    
    public partial class SelectNoticeView : UserControl
    {
        public SelectNoticeView(Member user, Object selectobject, ContentViewModel contentviewmodel)
        {
            InitializeComponent();

            this.DataContext = new SelectNoticeViewModel(user, selectobject, contentviewmodel);

            NoticeViewModel notice = selectobject as NoticeViewModel;

            //작성자가 아닐시 수정,삭제 불가
            if (!notice.MemberNo.Equals(user.MemberNo))
            {
                ContentText.IsReadOnly = true;
                TitleText.IsReadOnly = true;

                UpdateButton.Visibility = Visibility.Collapsed;
                DeleteButton.Visibility = Visibility.Collapsed;
                ResetButton.Visibility = Visibility.Collapsed;

            }
        }
    }
}
