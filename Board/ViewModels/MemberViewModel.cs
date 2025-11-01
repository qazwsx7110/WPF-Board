using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Collections.ObjectModel;
using Board.Models;

namespace Board.ViewModels
{
    public class MemberViewModel:INotifyPropertyChanged, BoadViewModelInterface
    {
        private Member member;

        public MemberViewModel() {

            member = new Member();
            
        }

        public int MemberNo
        {
            get => member.MemberNo;
            set
            {
                if (member.MemberNo != value)
                {
                    member.MemberNo = value;
                    OnPropertyChanged(nameof(MemberNo));
                }
            }
        }

        public string Id
        {
            get => member.Id;
            set
            {
                if (member.Id != value)
                {
                    member.Id = value;
                    OnPropertyChanged(nameof(Id));
                }
            }
        }

        public string PassWord
        {
            get => member.PassWord;
            set
            {
                if (member.PassWord != value)
                {
                    member.PassWord = value;
                    OnPropertyChanged(nameof(PassWord));
                }
            }
        }

        public string Name
        {
            get => member.Name;
            set
            {
                if (member.Name != value)
                {
                    member.Name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string Email
        {
            get => member.Email;
            set
            {
                if (member.Email != value)
                {
                    member.Email = value;
                    OnPropertyChanged(nameof(Email));
                }
            }
        }

        public DateTime JoinDate
        {
            get => member.JoinDate;
            set
            {
                if (member.JoinDate != value)
                {
                    member.JoinDate = value;
                    OnPropertyChanged(nameof(JoinDate));
                }
            }
        }

        public string Account
        {
            get => member.Account;
            set
            {
                if (member.Account != value)
                {
                    member.Account = value;
                    OnPropertyChanged(nameof(Account));
                }
            }
        }

        public string Profile
        {
            get => member.Profile;
            set
            {
                if (member.Profile != value)
                {
                    member.Profile = value;
                    OnPropertyChanged(nameof(Profile));
                }
            }
        }
       
        //view를 viewmodel로 변환
        public object ClassToViewModel(object classObject)
        {
            Member inputMember = classObject as Member;

            if (inputMember == null)
                throw new ArgumentException("Invalid object type. Expected Member.", nameof(classObject));

            MemberNo = inputMember.MemberNo;
            Id = inputMember.Id;
            PassWord = inputMember.PassWord;
            Name = inputMember.Name;
            Email = inputMember.Email;
            JoinDate = inputMember.JoinDate;
            Account = inputMember.Account;
            Profile = inputMember.Profile;

            return this;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
