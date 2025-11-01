using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Board.Models
{

    //공지사항 클래스
    public class Notice
    {
        public int NoticeNo { get; set; }

        public string Title { get; set; }

        public string Content { get; set; }

        public DateTime WriteDate { get; set; }

        public int MemberNo { get; set; }

        public string Writer { get; set; }
    }
}
