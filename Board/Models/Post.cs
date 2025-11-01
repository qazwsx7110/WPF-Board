using Board.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Board.Models
{

    //게시물 클래스
    public class Post
    {
        public int ArticleNo { get; set; }

        public int ParentNo { get; set; }

        public string Title { get; set; }

        public string Content { get; set; }

        public DateTime WriteDate { get; set; }

        public string Deleted { get; set; }

        public int MemberNo { get; set; }

        public string Name { get; set; }

    }
}
