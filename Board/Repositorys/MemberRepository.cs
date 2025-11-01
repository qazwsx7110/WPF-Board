using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows;
using Board.ViewModels;
using System.Collections.ObjectModel;
using Board.Models;
using System.IO;

namespace Board.Repositorys
{
    public class MemberRepository: BoardRepositoryInterface
    {
        //파일 경로
        private string folderPath = @"C:\SavedImages";

        //DB 연결 경로
        private readonly string connectionString =
            "Server=(localdb)\\MSSQLLocalDB;" + "Database=Board;Trusted_Connection=True;";

        //프로필 삭제
        public Boolean DeleteFile(string profile)
        {
            try
            {
                string filePath = Path.Combine(folderPath, profile);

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

        //회원가입
        public Boolean JoinMember(string id, string passWord, string name, string email, string account, string profile)
        {
            string query = "INSERT INTO dbo.member (id, password, name, email, join_date, account, profile) VALUES (@Id, @PassWord, @Name, @Email,  @JoinDate, @Account, @Profile)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@PassWord", passWord);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@JoinDate", DateTime.Now);
                command.Parameters.AddWithValue("@Account", account);
                command.Parameters.AddWithValue("@Profile", profile);
                
                try
                {
                    connection.Open();
                    int result = command.ExecuteNonQuery();
                    
                    if (result > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }

                catch (Exception ex)
                {
                    return false;
                }

            }
        }

        //회원정보 수정
        public Boolean UpdateMember(string id, string name, string passWord, string email,string profile)
        {
            string query = "UPDATE dbo.member SET password = @PassWord, name = @Name, email = @Email,profile = @Profile WHERE id = @Id;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@PassWord", passWord);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Profile", profile);

                try
                {
                    connection.Open();
                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        //로그인 
        public Member LoginMember(string id, string passWord)
        {
            string query = "SELECT * FROM dbo.member WHERE id = @Id AND password= @PassWord";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", id);
                    command.Parameters.AddWithValue("@PassWord", passWord);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Member member = new Member
                            {
                                MemberNo=reader.GetInt32(reader.GetOrdinal("member_no")),
                                Id = reader.GetString(reader.GetOrdinal("id")),
                                PassWord = reader.GetString(reader.GetOrdinal("password")),
                                Name = reader.GetString(reader.GetOrdinal("name")),
                                Email = reader.GetString(reader.GetOrdinal("email")),
                                JoinDate = reader.GetDateTime(reader.GetOrdinal("join_date")),
                                Account = reader.GetString(reader.GetOrdinal("account")),
                                Profile = reader.GetString(reader.GetOrdinal("profile"))
                            };

                            return member;
                        }
                    }

                }

                return null;
            }

            catch (Exception ex)
            {
                return null;
            }
        }

        //회원탈퇴
        public Boolean LeaveMember(string id, string profile)
        {

            string query = "DELETE FROM dbo.member WHERE id = @Id;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", id);
  
                try
                {
                    connection.Open();
                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        //프로필파일 삭제
                        DeleteFile(profile);

                        return true;
                    }

                    else
                    {
                        return false;
                    }
                }

                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        //아이디 중복체크
        public Boolean IdDuplicateCheck(string id)
        {
            string query = "SELECT COUNT(*) FROM dbo.member WHERE id = @Id";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", id);

                    connection.Open();

                    int count = (int)command.ExecuteScalar();

                    if (count > 0)
                    {
                        return true;
                    }

                    else
                    {
                        return false;
                    }

                }

            }

            catch (Exception ex)
            {
                return false;
            }

        }

        //조건에 만족하는 회원 총 인원
        public int TotalCount(string searchOrder, string searchMean) {

            var allowedSearchOrders = new HashSet<string> { "id", "name", "email" }; 

            if (!allowedSearchOrders.Contains(searchOrder))
            {
                throw new ArgumentException("잘못된 컬럼입니다.");
            }

            string query = $"SELECT COUNT(*) FROM dbo.member WHERE {searchOrder} LIKE @SearchMean";
            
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

        //조건에 맞는 회원 해당 페이지 리스트
        public IEnumerable<object> GridLoadList(string searchOrder, string searchMean, string sortOrder, string sortMean, int page) {

            var allowedSearchOrder = new HashSet<string> { "id", "name", "email" };

            if (!allowedSearchOrder.Contains(searchOrder))
            {
                throw new ArgumentException("잘못된 컬럼입니다.");
            }

            var allowedSortMean = new HashSet<string> { "id", "name", "email","join_date" };

            if (!allowedSortMean.Contains(sortMean))
            {
                throw new ArgumentException("잘못된 컬럼입니다.");
            }

            var allowedSortOrder = new HashSet<string> { "ASC", "DESC"};

            if (!allowedSortOrder.Contains(sortOrder))
            {
                throw new ArgumentException("잘못된 컬럼입니다.");
            }

            string query = $"SELECT * FROM dbo.Member WHERE {searchOrder} LIKE @SearchMean ORDER BY {sortMean} {sortOrder} OFFSET (@page-1)*@PageSize ROWS FETCH NEXT @PageSize ROWS ONLY";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@SearchMean", "%" + searchMean + "%");

                    command.Parameters.AddWithValue("@page", page);
                    command.Parameters.AddWithValue("@PageSize", 10);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        List<Member> memberlist = new List<Member>();

                        while (reader.Read())
                        {
     
                            Member member = new Member
                            {
                                MemberNo = reader.GetInt32(reader.GetOrdinal("member_no")),
                                Id = reader.GetString(reader.GetOrdinal("id")),
                                PassWord = reader.GetString(reader.GetOrdinal("password")),
                                Name = reader.GetString(reader.GetOrdinal("name")),
                                Email = reader.GetString(reader.GetOrdinal("email")),
                                JoinDate = reader.GetDateTime(reader.GetOrdinal("join_date")),
                                Account = reader.GetString(reader.GetOrdinal("account")),
                                Profile = reader.GetString(reader.GetOrdinal("profile"))
                            };

                            memberlist.Add(member);
                        }
                        
                        return memberlist;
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

