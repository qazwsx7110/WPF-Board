using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Collections.ObjectModel;
using Board.Models;

namespace Board.ViewModels
{
    public class PostViewModel:INotifyPropertyChanged
    {
        private Post post= new Post();

        public PostViewModel()
        {
            Children = new ObservableCollection<PostViewModel>();
        }

        public PostViewModel(Post post)
        {
            this.post = post;
            Children = new ObservableCollection<PostViewModel>();
        }

        public int ArticleNo
        {
            get => post.ArticleNo;
            set
            {
                if (post.ArticleNo != value)
                {
                    post.ArticleNo = value;
                    OnPropertyChanged(nameof(ArticleNo));
                }
            }
        }

        public int ParentNo
        {
            get => post.ParentNo;
            set
            {
                if (post.ParentNo != value)
                {
                    post.ParentNo = value;
                    OnPropertyChanged(nameof(ParentNo));
                }
            }
        }

        public string Title
        {
            get => post.Title;
            set
            {
                if (post.Title != value)
                {
                    post.Title = value;
                    OnPropertyChanged(nameof(Title));
                }
            }
        }

        public string Content
        {
            get => post.Content;
            set
            {
                if (post.Content != value)
                {
                    post.Content = value;
                    OnPropertyChanged(nameof(Content));
                }
            }
        }

        public DateTime WriteDate
        {
            get => post.WriteDate;
            set
            {
                if (post.WriteDate != value)
                {
                    post.WriteDate = value;
                    OnPropertyChanged(nameof(WriteDate));
                }
            }
        }

        public int MemberNo
        {
            get => post.MemberNo;
            set
            {
                if (post.MemberNo != value)
                {
                    post.MemberNo = value;
                    OnPropertyChanged(nameof(MemberNo));
                }
            }
        }

        public string Name
        {
            get => post.Name;
            set
            {
                if (post.Name != value)
                {
                    post.Name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string Deleted
        {
            get => post.Deleted;
            set
            {
                if (post.Deleted != value)
                {
                    post.Deleted = value;
                    OnPropertyChanged(nameof(Deleted));
                }
            }
        }

        public PostViewModel Clone()
        {
            return new PostViewModel
            {
                ArticleNo = this.ArticleNo,
                ParentNo = this.ParentNo,
                Title = this.Title,
                Content = this.Content,
                WriteDate = this.WriteDate,
                MemberNo = this.MemberNo,
                Name = this.Name,
                Deleted = this.Deleted
            };
        }

        //자식글
        ObservableCollection<PostViewModel> children;

        public ObservableCollection<PostViewModel> Children
        {

            get => children;
            set
            {
                if (children != value)
                {
                    children = value;
                    OnPropertyChanged(nameof(Children));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
