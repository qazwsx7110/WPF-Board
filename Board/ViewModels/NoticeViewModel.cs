using Board.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Board.ViewModels
{
    public class NoticeViewModel : INotifyPropertyChanged, BoadViewModelInterface
    {
        private Notice notice = new Notice();

        public int NoticeNo
        {
            get => notice.NoticeNo;
            set
            {
                if (notice.NoticeNo != value)
                {
                    notice.NoticeNo = value;
                    OnPropertyChanged(nameof(NoticeNo));
                }
            }
        }

        public string Title
        {
            get => notice.Title;
            set
            {
                if (notice.Title != value)
                {
                    notice.Title = value;
                    OnPropertyChanged(nameof(Title));
                }
            }
        }

        public string Content
        {
            get => notice.Content;
            set
            {
                if (notice.Content != value)
                {
                    notice.Content = value;
                    OnPropertyChanged(nameof(Content));
                }
            }
        }

        public DateTime WriteDate
        {
            get => notice.WriteDate;
            set
            {
                if (notice.WriteDate != value)
                {
                    notice.WriteDate = value;
                    OnPropertyChanged(nameof(WriteDate));
                }
            }
        }

        public int MemberNo
        {
            get => notice.MemberNo;
            set
            {
                if (notice.MemberNo != value)
                {
                    notice.MemberNo = value;
                    OnPropertyChanged(nameof(MemberNo));
                }
            }
        }

        public string Writer
        {
            get => notice.Writer;
            set
            {
                if (notice.Writer != value)
                {
                    notice.Writer = value;
                    OnPropertyChanged(nameof(Writer));
                }
            }
        }

        public NoticeViewModel Clone()
        {
            return new NoticeViewModel
            {
                NoticeNo = this.NoticeNo,
                Title = this.Title,
                Content = this.Content,
                WriteDate = this.WriteDate,
                MemberNo = this.MemberNo,
                Writer = this.Writer
            };
        }

        //class를 viewmodel로
        public object ClassToViewModel(object classObject)
        {
            Notice inputNotice = classObject as Notice;

            if (inputNotice == null)
                throw new ArgumentException("Invalid object type. Expected Member.", nameof(classObject));

            NoticeNo = inputNotice.NoticeNo;
            Title = inputNotice.Title;
            Content = inputNotice.Content;
            WriteDate = inputNotice.WriteDate;
            MemberNo = inputNotice.MemberNo;
            Writer = inputNotice.Writer;

            return this;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
