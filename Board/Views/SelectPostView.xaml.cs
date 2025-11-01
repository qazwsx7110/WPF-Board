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
    
    public partial class SelectPostView : UserControl
    {
        public SelectPostView(Member user,Object selectobject, ContentViewModel contentviewmodel)
        {
            InitializeComponent();
            
            this.DataContext = new SelectPostViewModel(user, selectobject, contentviewmodel);

            PostViewModel post = selectobject as PostViewModel;

            //작성자가 아닐시 수정,삭제 불가
            if (!post.MemberNo.Equals(user.MemberNo)) {
                ContentText.IsReadOnly = true;
                TitleText.IsReadOnly = true;

                UpdateButton.Visibility = Visibility.Collapsed;
                DeleteButton.Visibility = Visibility.Collapsed;
                ResetButton.Visibility = Visibility.Collapsed;
                UploadButton.Visibility = Visibility.Collapsed;

            }

        }

        //썸네일 클릭시 큰 화면으로
        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var imageControl = sender as Image;

            if (imageControl?.DataContext is AttachmentFileViewModel vm)
            {
                BigImage.Source = vm.FileSource; 
            }
        }
    }
}
