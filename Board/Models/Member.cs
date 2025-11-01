using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Board.Models
{

    //회원 클래스
    public class Member 
    {

        public int MemberNo { get; set; }

        public string Id { get; set; }

        public string PassWord { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public DateTime JoinDate { get; set; }

        public string Account { get; set; }

        public string Profile { get; set; }

    }
}
