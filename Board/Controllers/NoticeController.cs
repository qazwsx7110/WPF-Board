using Board.Models;
using Board.Repositorys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Board.Controllers
{
    class NoticeController : BoardControllerInterface
    {
        private readonly NoticeRepository noticeRepository;

        public NoticeController()
        {
            noticeRepository = new NoticeRepository();
        }

        //공지사항 개수
        public int TotalCount(string searchOrder, string searchMean)
        {
            return noticeRepository.TotalCount(searchOrder, searchMean);
        }

        //해당 페이지 공지사항
        public IEnumerable<object> GridLoadList(string searchOrder, string searchMean, string sortOrder, string sortMean, int page)
        {
            return noticeRepository.GridLoadList(searchOrder, searchMean, sortOrder, sortMean, page);
        }

        //공지사항 등록
        public Boolean WriteNotice(Notice notice)
        {
            return noticeRepository.WriteNotice(notice);
        }

        //공지사항 삭제
        public Boolean DeleteNotice(int noticeNo)
        {
            return noticeRepository.DeleteNotice(noticeNo);
        }

        //공지사항 수정
        public Boolean UpdateNotice(Notice notice)
        {
            return noticeRepository.UpdateNotice(notice);
        }

    }
}
