using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Board.Models;
using System.Windows;

namespace Board.Repositorys
{
    class NoticeRepository : BoardRepositoryInterface
    {
        //DB 연결 경로
        private readonly string connectionString =
           "Server=(localdb)\\MSSQLLocalDB;" + "Database=Board;Trusted_Connection=True;";

        //조건에 맞는 공지사항 해당 페이지 리스트
        public IEnumerable<object> GridLoadList(string searchOrder, string searchMean, string sortOrder, string sortMean, int page)
        {
            var allowedSearchOrder = new HashSet<string> { "title", "content", "titlecontent", "name" };

            if (!allowedSearchOrder.Contains(searchOrder))
            {
                throw new ArgumentException("잘못된 컬럼입니다.");
            }

            var allowedSortMean = new HashSet<string> { "title", "writedate", "name" };

            if (!allowedSortMean.Contains(sortMean))
            {
                throw new ArgumentException("잘못된 컬럼입니다.");
            }

            var allowedSortOrder = new HashSet<string> { "ASC", "DESC" };

            if (!allowedSortOrder.Contains(sortOrder))
            {
                throw new ArgumentException("잘못된 컬럼입니다.");
            }

            string searchOrderCondition = "";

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
                    searchOrderCondition = "name LIKE @SearchMean";
                    break;
                default:
                    searchOrderCondition = "1=1";
                    break;
            }

            string sortMeanCondition;

            switch (sortMean)
            {
                case "title":
                    sortMeanCondition = "title";
                    break;
                case "name":
                    sortMeanCondition = "name";
                    break;
                case "writedate":
                    sortMeanCondition = "write_date";
                    break;
                default:
                    sortMeanCondition = "write_date";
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
            string query = $@"SELECT 
                              notice_no,
                              title,
                              content,
                              write_date,
                              m.member_no,
                              name
                              FROM dbo.noticeboard n 
                              LEFT JOIN  dbo.member m 
                              ON n.member_no = m.member_no 
                              WHERE {searchOrderCondition} 
                              ORDER BY {sortMeanCondition} 
                              OFFSET (@page-1)*@PageSize ROWS FETCH NEXT @PageSize ROWS ONLY";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SearchMean", $"%{searchMean}%");

                        command.Parameters.AddWithValue("@page", page);
                        command.Parameters.AddWithValue("@PageSize", 10);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            List<Notice> noticeList = new List<Notice>();

                            while (reader.Read())
                            {
                                Notice notice = new Notice
                                {
                                    NoticeNo = reader.GetInt32(0),
                                    Title = reader.GetString(1),
                                    Content = reader.GetString(2),
                                    WriteDate = reader.GetDateTime(3),
                                    MemberNo = reader.GetInt32(4),
                                    Writer = reader.GetString(5)
                                };

                                noticeList.Add(notice);
                            }

                            return noticeList;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("업로드 또는 저장에 실패했습니다.", "FAIL");
                return null;
            }

        }

        //조건에 맞는 공지사항 총 개수
        public int TotalCount(string searchOrder, string searchMean)
        {

            var allowedSearchOrder = new HashSet<string> { "title", "content", "titlecontent", "name" };

            if (!allowedSearchOrder.Contains(searchOrder))
            {
                throw new ArgumentException("잘못된 컬럼입니다.");
            }

            string searchOrderCondition = "";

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
                    searchOrderCondition = "name LIKE @SearchMean";
                    break;
                default:
                    searchOrderCondition = "1=1";
                    break;
            }

            string query = $@"SELECT COUNT(*) 
                              FROM dbo.noticeboard n 
                              LEFT JOIN  dbo.member m 
                              ON n.member_no = m.member_no 
                              WHERE {searchOrderCondition}";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@SearchMean", "%" + searchMean + "%");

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

        //공지사항 등록
        public Boolean WriteNotice(Notice notice)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                try
                {
                    // 1. 게시글 쓰기
                    string insertNoticeQuery = @"INSERT INTO 
                                                 dbo.noticeboard(title, content, write_date, member_no) 
                                                 VALUES (@Title, @Content, @WriteDate, @MemberNo)";

                    SqlCommand noticeCmd = new SqlCommand(insertNoticeQuery, conn);
                    noticeCmd.Parameters.AddWithValue("@Title", notice.Title);
                    noticeCmd.Parameters.AddWithValue("@Content", notice.Content);
                    noticeCmd.Parameters.AddWithValue("@WriteDate", DateTime.Now);
                    noticeCmd.Parameters.AddWithValue("@MemberNo", notice.MemberNo);
                   
                    noticeCmd.ExecuteNonQuery();

                    return true;
                }

                catch (Exception ex)
                {

                    return false;
                }
            }

        }

        //공지사항 삭제
        public Boolean DeleteNotice(int noticeNo)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                try
                {
                    string deleteNoticeQuery = "DELETE FROM dbo.noticeboard WHERE notice_no = @NoticeNo";

                    SqlCommand noticeCmd = new SqlCommand(deleteNoticeQuery, conn);
                    noticeCmd.Parameters.AddWithValue("@NoticeNo", noticeNo);

                    noticeCmd.ExecuteNonQuery();

                    return true;
                }

                catch (Exception ex)
                {
                    return false;
                }
            }

        }

        //공지사항 수정
        public Boolean UpdateNotice(Notice notice)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                try
                {
                   
                    string updateNoticeQuery = @"UPDATE dbo.noticeboard 
                                                 SET title = @Title, content= @Content
                                                 WHERE notice_no = @NoticeNo";

                    SqlCommand noticeCmd = new SqlCommand(updateNoticeQuery, conn);
                    noticeCmd.Parameters.AddWithValue("@Title", notice.Title);
                    noticeCmd.Parameters.AddWithValue("@Content", notice.Content);
                    noticeCmd.Parameters.AddWithValue("@NoticeNo", notice.NoticeNo);

                    noticeCmd.ExecuteNonQuery();

                    return true;
                }

                catch (Exception ex)
                {

                    return false;
                }
            }

        }

    }
}
