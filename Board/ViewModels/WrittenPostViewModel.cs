using Board.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Board.ViewModels
{
    class WrittenPostViewModel : INotifyPropertyChanged, BoadViewModelInterface
    {
        private Post post = new Post();

        public WrittenPostViewModel()
        {
            Children = new ObservableCollection<PostViewModel>();
        }

        public WrittenPostViewModel(Post post)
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

        public WrittenPostViewModel Clone()
        {
            return new WrittenPostViewModel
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

        //class에서 viewmodel로 변환
        public object ClassToViewModel(object classObject)
        {
            Post inputPost = classObject as Post;

            if (inputPost == null)
                throw new ArgumentException("Invalid object type. Expected Member.", nameof(classObject));

            ArticleNo = inputPost.ArticleNo;
            ParentNo = inputPost.ParentNo;
            Title = inputPost.Title;
            Content = inputPost.Content;
            WriteDate = inputPost.WriteDate;
            Deleted = inputPost.Deleted;
            MemberNo = inputPost.MemberNo;
            Name = inputPost.Name;

            return this;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
