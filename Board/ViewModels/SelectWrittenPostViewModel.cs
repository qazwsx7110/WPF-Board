using Board.Controllers;
using Board.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Board.ViewModels
{
    class SelectWrittenPostViewModel : INotifyPropertyChanged
    {
        private ContentViewModel contentViewModel;

        private WrittenPostViewModel selectedWrittenPost;

        private PostBoardController postBoardController = new PostBoardController();

        public ObservableCollection<AttachmentFileViewModel> imageList;

        public ObservableCollection<AttachmentFileViewModel> ImageList
        {
            get => imageList;
            set
            {
                if (imageList != value)
                {
                    imageList = value;
                    OnPropertyChanged(nameof(ImageList));
                }
            }
        }

        public WrittenPostViewModel SelectedWrittenPost
        {
            get => selectedWrittenPost;
            set
            {
                selectedWrittenPost = value;
                OnPropertyChanged(nameof(SelectedWrittenPost));
            }
        }

        public ICommand BackCommand { get; set; }

        public SelectWrittenPostViewModel(Object selectobject, ContentViewModel contentviewmodel)
        {
            SelectedWrittenPost = (selectobject as WrittenPostViewModel).Clone();

            ImageList = FileListToObservableCollection(postBoardController.FileLoadList(SelectedWrittenPost.ArticleNo));

            this.contentViewModel = contentviewmodel;

            BackCommand = new RelayCommand(Back);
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

        //뒤로
        private void Back(object parameter)
        {
            contentViewModel.ChangeView("Member");

        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}