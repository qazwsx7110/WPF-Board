using Board.Controllers;
using Board.Models;
using Board.Repositorys;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Board.ViewModels
{
    class SelectPostViewModel : INotifyPropertyChanged
    {
        private ContentViewModel contentViewModel;

        private PostViewModel originalSelectedPost;

        private PostViewModel selectedPost;

        private PostBoardController postBoardController = new PostBoardController();

        public ObservableCollection<AttachmentFileViewModel> originalImageList;

        public ObservableCollection<AttachmentFileViewModel> uploadedImageList ;

        public ObservableCollection<AttachmentFileViewModel> UploadedImageList
        {
            get => uploadedImageList;
            set
            {
                if (uploadedImageList != value)
                {
                    uploadedImageList = value;
                    OnPropertyChanged(nameof(UploadedImageList));
                }
            }
        }
        
        public PostViewModel SelectedPost
        {
            get => selectedPost;
            set
            {
                selectedPost = value;
                OnPropertyChanged(nameof(SelectedPost));
            }
        }

        public ICommand ResetCommand { get; set; }

        public ICommand UploadFileCommand { get; set; }

        public ICommand BackCommand { get; set; }

        public ICommand RemoveThumbnailCommand { get; set; }

        public ICommand UpdatePostCommand { get; set; }

        public ICommand WriteReplyCommand { get; set; }

        public ICommand DeletePostCommand { get; set; }

        public SelectPostViewModel(Member user, Object selectobject, ContentViewModel contentviewmodel)
        {
            
            originalSelectedPost = (selectobject as PostViewModel).Clone();

            SelectedPost = (selectobject as PostViewModel).Clone();

            postBoardController.FileLoadList(originalSelectedPost.ArticleNo);

            originalImageList = FileListToObservableCollection(postBoardController.FileLoadList(originalSelectedPost.ArticleNo));

            UploadedImageList = FileListToObservableCollection(postBoardController.FileLoadList(originalSelectedPost.ArticleNo));

            this.contentViewModel = contentviewmodel;

            ResetCommand = new RelayCommand(Reset);

            BackCommand = new RelayCommand(Back);

            UploadFileCommand = new RelayCommand(UploadFile);

            RemoveThumbnailCommand = new RelayCommand(RemoveThumbnail);

            UpdatePostCommand = new RelayCommand(UpdatePost);

            WriteReplyCommand = new RelayCommand(WriteReply);

            DeletePostCommand = new RelayCommand(DeletePost);
        }

        //답글 쓰기
        private void WriteReply(object parameter)
        {
            contentViewModel.ChangePostView("WriteReply", selectedPost);         

        }

        //글삭제
        private void DeletePost(object parameter)
        {
            Boolean result = postBoardController.DeletePost(SelectedPost.ArticleNo, postBoardController.FileLoadList(originalSelectedPost.ArticleNo));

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
            SelectedPost = originalSelectedPost.Clone(); ;

            UploadedImageList = new ObservableCollection<AttachmentFileViewModel>(originalImageList);

        }

        //뒤로
        private void Back(object parameter)
        {
            contentViewModel.ChangeView("MainBoard");

        }

        //파일 업로드
        private void UploadFile(object parameter)
        {
            var dialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (dialog.ShowDialog() == true)
            {
                foreach (var file in dialog.FileNames)
                {
                    var image = new BitmapImage();
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.UriSource = new Uri(file);
                    image.EndInit();
                    image.Freeze();

                    var thumbnail = new BitmapImage();
                    thumbnail.BeginInit();
                    thumbnail.CacheOption = BitmapCacheOption.OnLoad;
                    thumbnail.UriSource = new Uri(file);
                    thumbnail.DecodePixelWidth = 50; // 썸네일 사이즈 조절
                    thumbnail.EndInit();
                    thumbnail.Freeze();

                    string originalFileName = System.IO.Path.GetFileName(file);

                    UploadedImageList.Add(new AttachmentFileViewModel
                    {
                        FileName = originalFileName,
                        StoredFileName = $"{DateTime.Now:yyyyMMdd_HHmmss}_{originalFileName}",
                        FileSource = image,
                        Thumbnail = thumbnail
                    });

                }
            }

        }

        //파일 리스트에서 제거
        private void RemoveThumbnail(object parameter)
        {
            if (parameter is AttachmentFileViewModel file)
            {
                UploadedImageList.Remove(file);
            }

        }

        //업데이트 게시글
        private void UpdatePost(object parameter)
        {
            Post post = new Post
            {
                ArticleNo = SelectedPost.ArticleNo,
                ParentNo = SelectedPost.ParentNo,
                Title = SelectedPost.Title,
                Content = SelectedPost.Content,
                MemberNo = SelectedPost.MemberNo,
                Name = SelectedPost.Name
            };

            Boolean result = postBoardController.UpdatePost(post, postBoardController.FileLoadList(originalSelectedPost.ArticleNo), ObservableCollectionToFileList(UploadedImageList));

            if (result == true)
            {
                MessageBox.Show("글을 수정하였습니다.", "WRITE");

            }
            else
            {
                MessageBox.Show("글수정에 실패하였습니다.", "FAILE");
            }

        }

        //List<AttachmentFile>를 ObservableCollection<AttachmentFileViewModel>로
        private ObservableCollection<AttachmentFileViewModel> FileListToObservableCollection(List<AttachmentFile> listFile)
        {
            ObservableCollection<AttachmentFileViewModel> observableCollectionFile = new ObservableCollection<AttachmentFileViewModel>();

            if (listFile != null && listFile.Any())
            {
                foreach (AttachmentFile file in listFile)
                {
                    AttachmentFileViewModel viewModel = new AttachmentFileViewModel
                    {
                        DataNo = file.DataNo,
                        PostNo = file.PostNo,
                        StoredFileName = file.StoredFileName,
                        FileName = file.FileName,
                        FileOrder = file.FileOrder,
                        FileSource = postBoardController.FileLoad(file.StoredFileName),
                        Thumbnail = postBoardController.ThumbnailLoad(file.StoredFileName)
                    };

                    observableCollectionFile.Add(viewModel);
                }
            }

            return observableCollectionFile;

        }

        //ObservableCollection<AttachmentFileViewModel>를 List<AttachmentFile>로
        private List<AttachmentFile> ObservableCollectionToFileList(ObservableCollection<AttachmentFileViewModel> observableCollectionFile)
        {
            List<AttachmentFile> listFile = new List<AttachmentFile>();

            if (observableCollectionFile != null && observableCollectionFile.Any())
            {
                foreach (AttachmentFileViewModel file in observableCollectionFile)
                {
                    AttachmentFile attachmentFile = new AttachmentFile
                    {
                        DataNo = file.DataNo,
                        PostNo = file.PostNo,
                        StoredFileName = file.StoredFileName,
                        FileName = file.FileName,
                        FileOrder = file.FileOrder,
                        FileSource = file.FileSource
                    };

                    listFile.Add(attachmentFile);
                }
            }

            return listFile;

        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
