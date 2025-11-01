using Board.Models;
using Board.Repositorys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace Board.Controllers
{
    public class PostBoardController: BoardControllerInterface
    {

        private readonly PostBoardRepository postBoardRepository;

        public PostBoardController()
        {
            postBoardRepository = new PostBoardRepository();
        }

        //게시글 작성
        public Boolean WritePost(Post post, List<AttachmentFile> fileList)
        {
            return postBoardRepository.WritePost(post, fileList);
        }

        //게시글 수정
        public Boolean UpdatePost(Post post, List<AttachmentFile> originalFileList, List<AttachmentFile> newFileList)
        {
            return postBoardRepository.UpdatePost(post, originalFileList, newFileList);
        }

        //게시글 삭제
        public Boolean DeletePost(int articleNo, List<AttachmentFile> fileList)
        {
            return postBoardRepository.DeletePost(articleNo, fileList);
        }

        //게시글 검색
        public List<Post> TreeViewLoadList(string searchOrder, string searchMean, string sortOrder, string sortMean)
        {
            return postBoardRepository.TreeViewLoadList(searchOrder, searchMean, sortOrder, sortMean);
        }

        //게시글 첨부 파일 검색
        public List<AttachmentFile> FileLoadList(int postNo)
        {
            return postBoardRepository.FileLoadList(postNo);
        }

        //저장소에서 파일 불러오기
        public BitmapImage FileLoad(string fileName)
        {
            return postBoardRepository.FileLoad(fileName);
        }

        //저장소에서 파일 썸네일로 불러오기
        public BitmapImage ThumbnailLoad(string fileName)
        {
            return postBoardRepository.Thumbnail(fileName);
        }

        //작성글 개수 
        public int TotalCount( string searchOrder, string searchMean)
        {
            return postBoardRepository.TotalCount( searchOrder, searchMean);
        }

        //작성글 리스트
        public IEnumerable<object> GridLoadList(string searchOrder, string searchMean, string sortOrder, string sortMean, int page)
        {
            return postBoardRepository.GridLoadList(searchOrder, searchMean, sortOrder, sortMean, page);
        }
    }
}
