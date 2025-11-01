using Board.Repositorys;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Board.Models;
using System.Windows;
using Microsoft.Win32;
using System.Windows.Media.Imaging;
using Board.Controllers;

namespace Board.ViewModels
{
    class WritePostBoardViewModel : INotifyPropertyChanged
    {
        private ContentViewModel contentViewModel;

        private PostViewModel post;

        public PostViewModel Post
        {
            get => post;
            set
            {
                post = value;
                OnPropertyChanged(nameof(Post));
            }
        }

        public ObservableCollection<AttachmentFileViewModel> uploadedImageList = new ObservableCollection<AttachmentFileViewModel>();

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

        private PostBoardController postBoardController = new PostBoardController();

        public ICommand WritePostCommand { get; set; }

        public ICommand UploadFileCommand { get; set; }

        public ICommand RemoveThumbnailCommand { get; set; }

        public WritePostBoardViewModel(Member user, ContentViewModel contentviewmodel)
        {
            post = new PostViewModel();

            this.contentViewModel = contentviewmodel;

            Post.ParentNo = 0;

            Post.MemberNo = user.MemberNo;
            
            WritePostCommand = new RelayCommand(WritePost);

            UploadFileCommand = new RelayCommand(UploadFile);

            RemoveThumbnailCommand = new RelayCommand(RemoveThumbnail);

        }

        //글쓰기
        private void WritePost(object parameter)
        {
            Post post = new Post
            {
                ArticleNo = Post.ArticleNo,
                ParentNo = Post.ParentNo,
                Title = Post.Title,
                Content = Post.Content,
                MemberNo = Post.MemberNo
            };

            Boolean result = postBoardController.WritePost(post, ObservableCollectionToFileList(UploadedImageList));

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
            if (parameter is AttachmentFileViewModel data)
            {
                UploadedImageList.Remove(data);
            }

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
