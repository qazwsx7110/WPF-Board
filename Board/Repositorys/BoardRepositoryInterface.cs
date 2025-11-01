using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace Board.Repositorys
{
    public interface BoardRepositoryInterface
    {
        //게시판 요소 총개수
        int TotalCount(string searchOrder, string searchMean);

        //선택 페이지 리스트
        IEnumerable<object> GridLoadList(string searchOrder, string searchMean, string sortOrder, string sortMean, int page);

    }
}
