using Board.Models;
using Board.Repositorys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Board.Controllers
{
    public class MemberController: BoardControllerInterface
    {
        private readonly MemberRepository memberRepository;

        public MemberController()
        {
            memberRepository = new MemberRepository();
        }

        //회원가입
        public Boolean JoinMember(string id, string passWord, string name, string email, string account, string profile)
        {
            return memberRepository.JoinMember(id, passWord, name, email, account, profile);
        }

        //회원정보 수정
        public Boolean UpdateMember(string id, string name, string passWord, string email, string profile)
        {
            return memberRepository.UpdateMember(id, name, passWord, email, profile);
        }

        //로그인
        public Member LoginMember(string id, string passWord)
        {
            return memberRepository.LoginMember(id, passWord);
        }

        //회원탈퇴
        public Boolean LeaveMember(string id, string profile)
        {
            return memberRepository.LeaveMember(id , profile);
        }

        //아이디 중복 체크
        public Boolean IdDuplicateCheck(string id)
        {
            return memberRepository.IdDuplicateCheck(id);
        }

        //회원 수
        public int TotalCount(string searchOrder, string searchMean)
        {
            return memberRepository.TotalCount(searchOrder, searchMean);
        }

        //회원 검색
        public IEnumerable<object> GridLoadList(string searchOrder, string searchMean, string sortOrder, string sortMean, int page)
        {
            return memberRepository.GridLoadList(searchOrder,searchMean,sortOrder,sortMean, page);
        }
       
    }
}