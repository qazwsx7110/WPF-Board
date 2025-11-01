using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Board.Controllers
{
    public interface BoardControllerInterface
    {
        //게시물 총개수
        int TotalCount(string searchOrder, string searchMean);

        //해당페이지 게시물 산출
        IEnumerable<object> GridLoadList(string searchOrder, string searchMean, string sortOrder, string sortMean, int page);

    }
}
