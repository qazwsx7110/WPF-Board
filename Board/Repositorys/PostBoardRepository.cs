using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Board.Models;
using Board.ViewModels;
using System.Windows;
using System.IO;
using System.Windows.Media.Imaging;

namespace Board.Repositorys
{
    class PostBoardRepository: BoardRepositoryInterface
    {
        //저장소 경로
        private string folderPath = @"C:\SavedImages";

        //DB 연결 경로
        private readonly string connectionString =
           "Server=(localdb)\\MSSQLLocalDB;" + "Database=Board;Trusted_Connection=True;";

        //파일 업로드
        public Boolean UploadFile(AttachmentFile attachmentFile) {

            try
            {
                string storedfilename = attachmentFile.StoredFileName;
                string savePath = Path.Combine(folderPath, storedfilename);

                // BitmapImage 가져오기
                BitmapImage file = attachmentFile.FileSource;

                // BitmapImage를 BitmapEncoder를 이용해 저장
                using (FileStream fileStream = new FileStream(savePath, FileMode.Create))
                {
                    // PngBitmapEncoder 사용 (JPEG 등으로도 가능)
                    PngBitmapEncoder encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(file));
                    encoder.Save(fileStream);
                }

                return true;
            }

            catch (Exception ex)
            {

                return false;
            }
        }

        //파일 삭제
        public Boolean DeleteFile(AttachmentFile attachmentFile)
        {
            try
            {
                string filePath = Path.Combine(folderPath, attachmentFile.StoredFileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }

                return false;
            }

            catch (Exception ex)
            {
                return false;
            }

        }

        //글 쓰기
        public Boolean WritePost(Post post, List<AttachmentFile> fileList)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. 게시글 저장
                    string insertPostQuery = @"INSERT INTO dbo.postboard (parent_no, title, content, write_date, member_no)
                                               OUTPUT INSERTED.article_no
                                               VALUES (@ParentNo, @Title, @Content, @WriteDate, @MemberNo)";

                    SqlCommand postCmd = new SqlCommand(insertPostQuery, conn, transaction);
                    postCmd.Parameters.AddWithValue("@ParentNo", post.ParentNo);
                    postCmd.Parameters.AddWithValue("@Title", post.Title);
                    postCmd.Parameters.AddWithValue("@Content", post.Content);
                    postCmd.Parameters.AddWithValue("@WriteDate", DateTime.Now);
                    postCmd.Parameters.AddWithValue("@MemberNo", post.MemberNo);

                    //저장 게시글 번호 저장
                    int articleNo = (int)postCmd.ExecuteScalar();

                    int order = 0;

                    // 2. 파일 업로드
                    foreach (AttachmentFile file in fileList)
                    {
                        // 파일 저장 시도
                        bool uploadResult = UploadFile(file);

                        if (!uploadResult)
                        {
                            throw new Exception("파일 업로드 실패");
                        }

                        // 파일 DB에 저장
                        string insertDataQuery = @"INSERT INTO dbo.attachmentfile (post_no, stored_file_name, file_name, file_order)
                                                   VALUES (@PostNo, @StoredFileName, @FileName, @FileOrder)";

                        SqlCommand dataCmd = new SqlCommand(insertDataQuery, conn, transaction);
                        dataCmd.Parameters.AddWithValue("@PostNo", articleNo);
                        dataCmd.Parameters.AddWithValue("@StoredFileName", file.StoredFileName);
                        dataCmd.Parameters.AddWithValue("@FileName", file.FileName);
                        dataCmd.Parameters.AddWithValue("@FileOrder", order);

                        dataCmd.ExecuteNonQuery();
                        order++;
                    }

                    // 3. Commit
                    transaction.Commit();

                    return true;
                }

                catch (Exception ex)
                {
                    // 4. 명령문 롤백
                    transaction.Rollback();

                    //실패한 파일 삭제(이미 저장된 것 있을 경우)
                    foreach (AttachmentFile file in fileList)
                    {
                        string savePath = Path.Combine(folderPath, file.StoredFileName);

                        if (File.Exists(savePath))
                        {
                            try { File.Delete(savePath); } catch { /* 무시 */ }
                        }
                    }

                    MessageBox.Show("업로드 또는 저장에 실패했습니다.", "FAIL");
                    return false;
                }
            }
        }

        //업데이트 게시물
        public Boolean UpdatePost(Post post, List<AttachmentFile> originalFileList, List<AttachmentFile> newFileList)
        {
            //백업이미지이동
            string tempBackupFolder = Path.Combine(folderPath, "temp_backup");

            Directory.CreateDirectory(tempBackupFolder); // 임시 폴더 생성

            //임시 폴더에 원래 파일 이동
            foreach (AttachmentFile file in originalFileList)
            {
                string originalPath = Path.Combine(folderPath, file.StoredFileName);

                string tempPath = Path.Combine(tempBackupFolder, file.StoredFileName);

                if (File.Exists(originalPath))
                {
                    File.Move(originalPath, tempPath);

                }
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. 게시글 수정
                    string updatePostQuery = @"UPDATE dbo.postboard 
                                               SET title = @Title,content= @Content
                                               WHERE article_no = @AticleNo";

                    SqlCommand postCmd = new SqlCommand(updatePostQuery, conn, transaction);
                    postCmd.Parameters.AddWithValue("@Title", post.Title);
                    postCmd.Parameters.AddWithValue("@Content", post.Content);
                    postCmd.Parameters.AddWithValue("@AticleNo", post.ArticleNo);

                    postCmd.ExecuteNonQuery();

                    int articleNo = post.ArticleNo;

                    int order = 0;

                    // 2. 첨부파일 DB에서 삭제
                    string deleteOldDataQuery = "DELETE FROM dbo.attachmentfile WHERE post_no = @PostNo";
                    SqlCommand deleteCmd = new SqlCommand(deleteOldDataQuery, conn, transaction);
                    deleteCmd.Parameters.AddWithValue("@PostNo", articleNo);
                    deleteCmd.ExecuteNonQuery();

                    // 3.데이터 업데이트
                    foreach (AttachmentFile file in newFileList)
                    {
                        // 파일 저장 시도
                        bool uploadResult = UploadFile(file);

                        if (!uploadResult)
                        {
                            throw new Exception("파일 업로드 실패");
                        }

                        // 파일 DB 에 저장
                        string insertDataQuery = @"INSERT INTO dbo.attachmentfile (post_no, stored_file_name, file_name, file_order)
                                                   VALUES (@PostNo, @StoredFileName, @FileName, @FileOrder)";

                        SqlCommand dataCmd = new SqlCommand(insertDataQuery, conn, transaction);
                        dataCmd.Parameters.AddWithValue("@PostNo", articleNo);
                        dataCmd.Parameters.AddWithValue("@StoredFileName", file.StoredFileName);
                        dataCmd.Parameters.AddWithValue("@FileName", file.FileName);
                        dataCmd.Parameters.AddWithValue("@FileOrder", order);

                        dataCmd.ExecuteNonQuery();

                        order++;
                    }

                    // 3. Commit
                    transaction.Commit();

                    if (Directory.Exists(tempBackupFolder))
                    {
                        Directory.Delete(tempBackupFolder, true); // 하위 파일까지 모두 삭제
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    // 4. 명령문 롤백
                    transaction.Rollback();

                    // 실패한 파일 삭제 (이미 저장된 것 있을 경우)
                    foreach (AttachmentFile file in newFileList)
                    {
                        string savePath = Path.Combine(folderPath, file.StoredFileName);

                        if (File.Exists(savePath))
                        {
                            try { File.Delete(savePath); } catch { /* 무시 */ }
                        }
                    }

                    //임시폴더 에서 원래 위치로 복귀
                    foreach (AttachmentFile file in originalFileList)
                    {
                        string tempPath = Path.Combine(tempBackupFolder, file.StoredFileName);

                        string originalPath = Path.Combine(folderPath, file.StoredFileName);

                        if (File.Exists(tempPath))
                        {
                            File.Move(tempPath, originalPath); // 원래 위치로 복원
                        }
                    }

                    if (Directory.Exists(tempBackupFolder))
                    {
                        Directory.Delete(tempBackupFolder, true); // 하위 파일까지 모두 삭제
                    }

                    MessageBox.Show("업로드 또는 저장에 실패했습니다.", "FAIL");
                    return false;
                }
            }
        }

        //삭제 게시물
        public Boolean DeletePost(int articleNo, List<AttachmentFile> fileList)
        {

            int deleteArticleNo = articleNo;

            //백업이미지이동
            string tempBackupFolder = Path.Combine(folderPath, "temp_backup");

            Directory.CreateDirectory(tempBackupFolder); // 임시 폴더 생성

            //임시 폴더로 파일 이동
            foreach (AttachmentFile file in fileList)
            {
                string originalPath = Path.Combine(folderPath, file.StoredFileName);

                string tempPath = Path.Combine(tempBackupFolder, file.StoredFileName);

                if (File.Exists(originalPath))
                {
                    File.Move(originalPath, tempPath);

                }
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. 게시글 수정
                    string updatePostQuery = @"UPDATE dbo.postboard 
                                               SET title = @Title, content= @Content, deleted= 'Y'
                                               WHERE article_no = @AticleNo";

                    SqlCommand postCmd = new SqlCommand(updatePostQuery, conn, transaction);
                    postCmd.Parameters.AddWithValue("@AticleNo", deleteArticleNo);
                    postCmd.Parameters.AddWithValue("@Title", "삭제된 글입니다.");
                    postCmd.Parameters.AddWithValue("@Content", "");

                    postCmd.ExecuteNonQuery();

                    // 2. 파일 삭제
                    string deleteOldDataQuery = "DELETE FROM dbo.attachmentfile WHERE post_no = @PostNo";
                    SqlCommand deleteCmd = new SqlCommand(deleteOldDataQuery, conn, transaction);
                    deleteCmd.Parameters.AddWithValue("@PostNo", deleteArticleNo);
                    deleteCmd.ExecuteNonQuery();

                    // 3. Commit
                    transaction.Commit();

                    if (Directory.Exists(tempBackupFolder))
                    {
                        Directory.Delete(tempBackupFolder, true); // 하위 파일까지 모두 삭제
                    }

                    return true;
                }

                catch (Exception ex)
                {
                    // 4. 명령문 롤백
                    transaction.Rollback();

                    //임시파일 원래 위치로 복귀
                    foreach (AttachmentFile file in fileList)
                    {
                        string tempPath = Path.Combine(tempBackupFolder, file.StoredFileName);

                        string originalPath = Path.Combine(folderPath, file.StoredFileName);

                        if (File.Exists(tempPath))
                        {
                            File.Move(tempPath, originalPath); // 원래 위치로 복원
                        }
                    }

                    if (Directory.Exists(tempBackupFolder))
                    {
                        Directory.Delete(tempBackupFolder, true); // 하위 파일까지 모두 삭제
                    }

                    MessageBox.Show("글 삭제에 실패했습니다.", "FAIL");

                    return false;
                }
            }
        }

        //게시글 목록
        public List<Post> TreeViewLoadList(string searchOrder, string searchMean, string sortOrder, string sortMean)
        {

            string searchOrderCondition = "";
            string ifSeachName = " ";

            switch (searchOrder)
            {
                case "title":
                    searchOrderCondition = "title LIKE @SearchMean";
                    break;
                case "content":
                    searchOrderCondition = "content LIKE @SearchMean";
                    break;
                case "titlecontent":
                    searchOrderCondition = "(title LIKE @SearchMean OR content LIKE @SearchMean)";
                    break;
                case "name":
                    ifSeachName = "LEFT JOIN dbo.member m ON b.member_no = m.member_no";
                    searchOrderCondition = "name LIKE @SearchMean";
                    break;
                default:
                    searchOrderCondition = "1=1";
                    break;
            }

            string sortMeanCondition;

            switch (sortMean)
            {
                case "name":
                    sortMeanCondition = "name";
                    break;
                case "writedate":
                    sortMeanCondition = "rp.write_date";
                    break;
                default:
                    sortMeanCondition = "rp.write_date";
                    break;
            }

            switch (sortOrder?.ToUpper())
            {
                case "ASC":
                    sortMeanCondition += " ASC";
                    break;
                case "DESC":
                    sortMeanCondition += " DESC";
                    break;
                default:
                    sortMeanCondition += " ASC";
                    break;
            }

            List<Post> posts = new List<Post>();

            string query = $@"
                WITH RecursivePosts AS (
                    SELECT
                        b.article_no,
                        b.parent_no,
                        b.title,
                        b.content,
                        b.write_date,
                        b.member_no,
                        b.deleted
                    FROM dbo.postboard b
                    {ifSeachName}
                    WHERE Parent_no = 0
                      AND b.deleted LIKE 'N'
                      AND {searchOrderCondition}

                    UNION ALL

                    SELECT
                        b.article_no,
                        b.parent_no,
                        b.title,
                        b.content,
                        b.write_date,
                        b.member_no,
                        b.deleted
                    FROM dbo.postboard b
                    INNER JOIN RecursivePosts rp ON b.parent_no = rp.article_no
                )
                SELECT
                    rp.article_no,
                    rp.parent_no,
                    rp.title,
                    rp.content,
                    rp.write_date,
                    rp.member_no,
                    ISNULL(m.name, N'탈퇴회원') AS name,
                    rp.deleted
                FROM RecursivePosts rp
                LEFT JOIN dbo.member m ON rp.member_no = m.member_no
                ORDER BY {sortMeanCondition};
            ";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SearchMean", $"%{searchMean}%");

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Post post = new Post
                                {
                                    ArticleNo = reader.GetInt32(0),
                                    ParentNo = reader.GetInt32(1),
                                    Title = reader.GetString(2),
                                    Content = reader.GetString(3),
                                    WriteDate = reader.GetDateTime(4),
                                    MemberNo = reader.GetInt32(5),
                                    Name = reader.GetString(6),
                                    Deleted = reader.GetString(7)
                                };

                                posts.Add(post);
                            }


                        }

                    }
                }
            }

            catch (Exception ex)
            {
                return null;
            }

            return posts;

        }

        //파일리스트
        public List<AttachmentFile> FileLoadList(int postNo)
        {
            List<AttachmentFile> fileList = new List<AttachmentFile>();

            string query = $@"SELECT *
                              FROM dbo.attachmentfile
                              WHERE post_no = @PostNo
                              ORDER BY file_order;
                              ";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PostNo", $"{postNo}");

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string imagePath = Path.Combine(folderPath, reader.GetString(2));

                                BitmapImage image = new BitmapImage();
                                BitmapImage thumbnail = new BitmapImage();

                                try
                                {
                                    if (File.Exists(imagePath))
                                    {
                                        image.BeginInit(); image.CacheOption = BitmapCacheOption.OnLoad; // 이미지를 즉시 로드하고 스트림을 해제
                                        image.UriSource = new Uri(imagePath, UriKind.Absolute);
                                        image.EndInit();
                                        image.Freeze(); // UI 스레드 외부에서 사용 가능하게 만듦

                                        thumbnail.BeginInit(); thumbnail.CacheOption = BitmapCacheOption.OnLoad; // 이미지를 즉시 로드하고 스트림을 해제
                                        thumbnail.UriSource = new Uri(imagePath, UriKind.Absolute);
                                        thumbnail.DecodePixelWidth = 50; // 썸네일 크기 설정
                                        thumbnail.EndInit();
                                        thumbnail.Freeze(); // UI 스레드 외부에서 사용 가능하게 만듦
                                    }

                                    else
                                    {
                                        image = null;
                                        thumbnail = null;
                                        MessageBox.Show("이미지 로딩 실패");
                                    }
                                }

                                catch (Exception ex)
                                {
                                    image = null;
                                    thumbnail = null;
                                }

                                AttachmentFile file = new AttachmentFile
                                {
                                    DataNo = reader.GetInt32(0),
                                    PostNo = reader.GetInt32(1),
                                    StoredFileName = reader.GetString(2),
                                    FileName = reader.GetString(3),
                                    FileOrder = reader.GetInt32(4),
                                    FileSource = image,
                                    Thumbnail = thumbnail
                                };

                                fileList.Add(file);
                            }


                        }

                    }
                }
            }

            catch (Exception ex)
            {
                return null;
            }


            return fileList;
        }

        //원본파일 호출
        public BitmapImage FileLoad(string file)
        {

            string fullPath = Path.Combine(folderPath, file);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"File not found: {fullPath}");

            BitmapImage bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad; 
            bitmap.EndInit();
            bitmap.Freeze(); 

            return bitmap;
        }

        //썸내일 호출
        public BitmapImage Thumbnail(string file)
        {

            string fullPath = Path.Combine(folderPath, file);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"File not found: {fullPath}");

            BitmapImage bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
            bitmap.DecodePixelWidth = 50;
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            bitmap.Freeze(); 

            return bitmap;
        }

        //조건에 맞는 작성글 개수
        public int TotalCount(string searchOrder, string searchMean)
        {
            var allowedSearchOrder = new HashSet<string> { "member_no" };

            if (!allowedSearchOrder.Contains(searchOrder))
            {
                throw new ArgumentException("잘못된 컬럼입니다.");
            }

            string query = $@"SELECT COUNT(*) 
                              FROM dbo.postboard                             
                              WHERE {searchOrder} = @SearchMean";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@SearchMean", searchMean);

                    connection.Open();

                    int count = (int)command.ExecuteScalar();

                    return count;

                }

            }

            catch (Exception ex)
            {
                return 0;
            }
        }

        //조건에 맞는 작성글 리스트
        public IEnumerable<object> GridLoadList( string searchOrder, string searchMean, string sortOrder, string sortMean, int page)
        {

            var allowedSearchOrder = new HashSet<string> { "member_no" };

            if (!allowedSearchOrder.Contains(searchOrder))
            {
                throw new ArgumentException("잘못된 컬럼입니다.");
            }

            var allowedSortMean = new HashSet<string> { "title", "write_date" };

            if (!allowedSortMean.Contains(sortMean))
            {
                throw new ArgumentException("잘못된 컬럼입니다.");
            }

            var allowedSortOrder = new HashSet<string> { "ASC", "DESC" };

            if (!allowedSortOrder.Contains(sortOrder))
            {
                throw new ArgumentException("잘못된 컬럼입니다.");
            }

            string query = $@"SELECT 
                              article_no,
                              parent_no,
                              title,
                              content,
                              write_date,
                              deleted,
                              p.member_no,
                              m.name
                              FROM dbo.postboard p
                              JOIN dbo.member m 
                              ON p.member_no = m.member_no
                              WHERE p.{searchOrder} = @SearchMean 
                              ORDER BY {sortMean} {sortOrder} 
                              OFFSET (@page-1)*@PageSize ROWS FETCH NEXT @PageSize ROWS ONLY";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@SearchMean", searchMean );

                    command.Parameters.AddWithValue("@page", page);
                    command.Parameters.AddWithValue("@PageSize", 10);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        List<Post> postlist = new List<Post>();

                        while (reader.Read())
                        {

                            Post post = new Post
                            {
                                ArticleNo = reader.GetInt32(reader.GetOrdinal("article_no")),
                                ParentNo = reader.GetInt32(reader.GetOrdinal("parent_no")),
                                Title = reader.GetString(reader.GetOrdinal("title")),
                                Content = reader.GetString(reader.GetOrdinal("content")),
                                WriteDate = reader.GetDateTime(reader.GetOrdinal("write_date")),
                                Deleted = reader.GetString(reader.GetOrdinal("deleted")),
                                MemberNo = reader.GetInt32(reader.GetOrdinal("member_no")),
                                Name = reader.GetString(reader.GetOrdinal("name"))
                            };

                            postlist.Add(post);
                        }

                        return postlist;
                    }

                }

            }

            catch (Exception ex)
            {
                return null;
            }

        }
    }
}

