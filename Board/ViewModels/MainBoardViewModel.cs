using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows.Input;
using Board.Repositorys;
using Board.Models;
using Board.Controllers;

namespace Board.ViewModels
{
    class MainBoardViewModel : INotifyPropertyChanged
    {
        //내용 화면 viewmodel
        private ContentViewModel contentViewModel;

        //게시글 리스트
        private ObservableCollection<PostViewModel> posts;

        private PostBoardController postBoardController;

        public ICommand PostSearchCommand { get; set; }

        private string postSearchOrder;
        private string postSortMean;
        private string postSearchMean;
        private string postSortOrder;

        public string PostSearchOrder
        {
            get => postSearchOrder;
            set
            {
                if (postSearchOrder != value)
                {
                    postSearchOrder = value;
                    OnPropertyChanged(nameof(PostSearchOrder));
                }
            }
        }

        public string PostSortMean
        {
            get => postSortMean;
            set
            {
                if (postSortMean != value)
                {
                    postSortMean = value;
                    OnPropertyChanged(nameof(PostSortMean));
                }
            }
        }

        public string PostSearchMean
        {
            get => postSearchMean;
            set
            {
                if (postSearchMean != value)
                {
                    postSearchMean = value;
                    OnPropertyChanged(nameof(PostSearchMean));
                }
            }
        }

        public string PostSortOrder
        {
            get => postSortOrder;
            set
            {
                if (postSortOrder != value)
                {
                    postSortOrder = value;
                    OnPropertyChanged(nameof(PostSortOrder));
                }
            }
        }

        public ObservableCollection<PostViewModel> Posts
        {
            get => posts;
            set
            {
                posts = value;
                OnPropertyChanged(nameof(Posts));
            }
        }

        //공지사항 viewmodel 바인딩
        private BoardViewModel noticeViewModel;

        public BoardViewModel NoticeViewModel
        {
            get => noticeViewModel;
            set
            {
                noticeViewModel = value;
                OnPropertyChanged(nameof(NoticeViewModel));
            }
        }

        public MainBoardViewModel(string searchorder, string searchmean, string sortorder, string sortmean, ContentViewModel contentviewmodel)
        {
            //게시판 바인딩
            postBoardController = new PostBoardController();

            PostSearchOrder = searchorder;
            PostSortMean = sortmean;
            PostSearchMean = searchmean;
            PostSortOrder = sortorder;

            this.contentViewModel = contentviewmodel;

            PostSearchCommand = new RelayCommand(PostSearch);

            Posts = BuildHierarchy(postBoardController.TreeViewLoadList(PostSearchOrder, PostSearchMean, PostSortOrder, PostSortMean));

            //공지사항 바인딩
            NoticeController noticeController = new NoticeController();
          
            NoticeViewModel = new BoardViewModel(noticeController, "Board.ViewModels.NoticeViewModel", searchorder, searchmean, sortorder, sortmean);

        }

        //검색한 리스트 생성
        private void PostSearch(object parameter)
        {

            Posts = BuildHierarchy(postBoardController.TreeViewLoadList(PostSearchOrder, PostSearchMean, PostSortOrder, PostSortMean));
            
        }

        //게시글로 이동
        public void GoPost(object selectedPost)
        {
            PostViewModel postViewModel = selectedPost as PostViewModel;

            if (postViewModel.Deleted.Equals("N"))
            {
                contentViewModel.ChangePostView("SelectPost", selectedPost);
            }
        }

        //공지사항글로 이동
        public void GoNotice(object selectedNotice)
        {
            NoticeViewModel noticeViewModel = selectedNotice as NoticeViewModel;

            contentViewModel.ChangePostView("SelectNotice", noticeViewModel);
            
        }

        //답글 형성
        private ObservableCollection<PostViewModel> BuildHierarchy(List<Post> postList)
        {

            ObservableCollection<PostViewModel> PostViewModelList = new ObservableCollection<PostViewModel>();

            //post객체 클래스에서 viewmodel로 변환후 리스트 추가
            foreach (Post post in postList)
            {
                PostViewModel postViewModel = new PostViewModel(post);

                PostViewModelList.Add(postViewModel);
            }

            //ArticleNo로 찾기
            var lookup = PostViewModelList.ToDictionary(p => p.ArticleNo);

            ObservableCollection<PostViewModel> rootItems = new ObservableCollection<PostViewModel>();

            //최상위 부모글 추가
            foreach (PostViewModel post in PostViewModelList)
            {
                if (post.ParentNo == 0)
                {
                    rootItems.Add(post);
                }

                //자식글 부모글의 자식에 추가
                else if (lookup.ContainsKey(post.ParentNo))
                {
                    lookup[post.ParentNo].Children.Add(post);

                }
            }

            // 자식 노드들을 WriteDate 기준으로 정렬
            foreach (PostViewModel post in PostViewModelList)
            {
                if (post.Children != null && post.Children.Count > 1)
                {
                    var sortedChildren = post.Children.OrderBy(c => c.WriteDate).ToList();

                    post.Children.Clear();

                    foreach (var child in sortedChildren)
                    {
                        post.Children.Add(child);
                    }
                }
            }
            
            return rootItems;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
