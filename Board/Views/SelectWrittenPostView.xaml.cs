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
    
    public partial class SelectWrittenPostView : UserControl
    {
        public SelectWrittenPostView(Object selectobject, ContentViewModel contentviewmodel)
        {
            InitializeComponent();

            this.DataContext = new SelectWrittenPostViewModel(selectobject, contentviewmodel);
        }

        //썸네일 클릭시 큰 화면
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
