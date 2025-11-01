using Board.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace Board.ViewModels
{
    class AttachmentFileViewModel : INotifyPropertyChanged
    {
        private AttachmentFile attachmentFile;

        public AttachmentFileViewModel()
        {

            attachmentFile = new AttachmentFile();

        }

        public int DataNo
        {
            get => attachmentFile.DataNo;
            set
            {
                if (attachmentFile.DataNo != value)
                {
                    attachmentFile.DataNo = value;
                    OnPropertyChanged(nameof(DataNo));
                }
            }
        }

        public int PostNo
        {
            get => attachmentFile.PostNo;
            set
            {
                if (attachmentFile.PostNo != value)
                {
                    attachmentFile.PostNo = value;
                    OnPropertyChanged(nameof(PostNo));
                }
            }
        }

        public string StoredFileName
        {
            get => attachmentFile.StoredFileName;
            set
            {
                if (attachmentFile.StoredFileName != value)
                {
                    attachmentFile.StoredFileName = value;
                    OnPropertyChanged(nameof(StoredFileName));
                }
            }
        }

        public string FileName
        {
            get => attachmentFile.FileName;
            set
            {
                if (attachmentFile.FileName != value)
                {
                    attachmentFile.FileName = value;
                    OnPropertyChanged(nameof(FileName));
                }
            }
        }

        public int FileOrder
        {
            get => attachmentFile.FileOrder;
            set
            {
                if (attachmentFile.FileOrder != value)
                {
                    attachmentFile.FileOrder = value;
                    OnPropertyChanged(nameof(FileOrder));
                }
            }
        }

        public BitmapImage FileSource
        {
            get => attachmentFile.FileSource;
            set
            {
                if (attachmentFile.FileSource != value)
                {
                    attachmentFile.FileSource = value;
                    OnPropertyChanged(nameof(FileSource));
                }
            }
        }

        public BitmapImage Thumbnail
        {
            get => attachmentFile.Thumbnail;
            set
            {
                if (attachmentFile.Thumbnail != value)
                {
                    attachmentFile.Thumbnail = value;
                    OnPropertyChanged(nameof(Thumbnail));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
