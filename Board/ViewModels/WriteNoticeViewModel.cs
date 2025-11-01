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
    class WriteNoticeViewModel
    {
        private ContentViewModel contentViewModel;

        private NoticeViewModel notice;

        public NoticeViewModel Notice
        {
            get => notice;
            set
            {
                notice = value;
                OnPropertyChanged(nameof(Notice));
            }
        }

        private NoticeController noticeController = new NoticeController();

        public ICommand WriteNoticeCommand { get; set; }

        public WriteNoticeViewModel(Member user, ContentViewModel contentviewmodel)
        {
            notice = new NoticeViewModel();

            this.contentViewModel = contentviewmodel;

            Notice.MemberNo = user.MemberNo;

            WriteNoticeCommand = new RelayCommand(WriteNotice);

        }

        //글쓰기
        private void WriteNotice(object parameter)
        {
            Notice notice = new Notice
            {
                Title = Notice.Title,
                Content = Notice.Content,
                MemberNo = Notice.MemberNo
            };

            Boolean result = noticeController.WriteNotice(notice);

            if (result == true)
            {
                MessageBox.Show("글을 등록하였습니다.", "WRITE");

                contentViewModel.ChangeView("MainBoard");

            }
            else
            {
                MessageBox.Show("글등록에 실패하였습니다.", "FAILE");
            }

        }


        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
