using Board.Controllers;
using Board.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Board.ViewModels
{
    class SelectNoticeViewModel : INotifyPropertyChanged
    {
        private ContentViewModel contentViewModel;

        private NoticeViewModel originalSelectedNotice;

        private NoticeViewModel selectedNotice;

        private NoticeController noticeController = new NoticeController();

        public ICommand ResetCommand { get; set; }

        public ICommand BackCommand { get; set; }

        public ICommand UpdateNoticeCommand { get; set; }

        public ICommand DeleteNoticeCommand { get; set; }

        public NoticeViewModel SelectedNotice
        {
            get => selectedNotice;
            set
            {
                selectedNotice = value;
                OnPropertyChanged(nameof(SelectedNotice));
            }
        }

        public SelectNoticeViewModel(Member user, Object selectobject, ContentViewModel contentviewmodel)
        {
            originalSelectedNotice = (selectobject as NoticeViewModel).Clone();

            selectedNotice = (selectobject as NoticeViewModel).Clone();

            this.contentViewModel = contentviewmodel;

            ResetCommand = new RelayCommand(Reset);

            BackCommand = new RelayCommand(Back);

            UpdateNoticeCommand = new RelayCommand(UpdateNotice);

            DeleteNoticeCommand = new RelayCommand(DeleteNotice);
        }

        //글삭제
        private void DeleteNotice(object parameter)
        {

            Boolean result = noticeController.DeleteNotice(SelectedNotice.NoticeNo);

            if (result == true)
            {
                MessageBox.Show("글을 삭제하였습니다.", "DELETE");

                contentViewModel.ChangeView("MainBoard");
            }
            else
            {
                MessageBox.Show("글삭제에 실패하였습니다.", "FAILE");
            }


        }

        //초기화
        private void Reset(object parameter)
        {

            SelectedNotice = originalSelectedNotice.Clone(); ;

        }

        //뒤로
        private void Back(object parameter)
        {
            contentViewModel.ChangeView("MainBoard");

        }

        //업데이트 게시글
        private void UpdateNotice(object parameter)
        {
            Notice notice = new Notice
            {
                NoticeNo = SelectedNotice.NoticeNo,
                Title = SelectedNotice.Title,
                Content = SelectedNotice.Content
            };

            Boolean result = noticeController.UpdateNotice(notice);

            if (result == true)
            {
                MessageBox.Show("글을 수정하였습니다.", "WRITE");

            }
            else
            {
                MessageBox.Show("글수정에 실패하였습니다.", "FAILE");
            }

        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
