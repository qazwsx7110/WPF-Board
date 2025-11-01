using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace Board.Models
{

    //첨부파일 클래스
    public class AttachmentFile
    {

        public int DataNo { get; set; }

        public int PostNo { get; set; }

        public string StoredFileName { get; set; }

        public string FileName { get; set; }

        public int FileOrder { get; set; }

        public BitmapImage FileSource { get; set; }

        public BitmapImage Thumbnail { get; set; }

    }
}
