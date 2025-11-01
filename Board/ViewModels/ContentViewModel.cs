using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Windows.Input;
using System.Windows;
using Board.Models;
using Board.Views;

namespace Board.ViewModels
{
    public class ContentViewModel : INotifyPropertyChanged
    {
        private object currentView;

        public object CurrentView
        {
            get => currentView;
            set
            {
                currentView = value;
                OnPropertyChanged(nameof(CurrentView));
            }
        }

        //접속자 정보
        public Member user;

        public Member User
        {
            get => user;
            set
            {
                user = value;
                OnPropertyChanged(nameof(User));
            }

        }

        public ICommand LogOutCommand { get; }
        public ICommand ChangeViewCommand { get; }

        public ContentViewModel(Member member)
        {
            User = member;

            CurrentView =new HomeView();

            ChangeViewCommand = new RelayCommand(ChangeView);

            LogOutCommand = new RelayCommand(LogOut);

        }

        public void UpdateUserInfo(Member member)
        {
            User = member;
        }

        //내용 바꿈
        public void ChangeView(object parameter)
        {
            switch (parameter as string)
            {
                case "Home":
                    CurrentView = new HomeView();
                 break;
                case "Member":
                    CurrentView = new MemberListView(user, this);
                    break;
                case "MainBoard":
                    CurrentView = new MainBoardView(this);
                    break;
                case "MyInfo":
                    CurrentView = new MyInfoView(this);
                    break;
                case "WritePostBoard":
                    CurrentView = new WritePostBoardView(user,this);
                    break;
                case "WriteNotice":
                    CurrentView = new WriteNoticeView(user, this);
                    break;
            }

        }

        //내용 글로 이동
        public void ChangePostView(object parameter, object selectobject)
        {
            switch (parameter as string)
            {
                case "SelectPost":
                    CurrentView = new SelectPostView(user, selectobject, this);
                    break;
                case "WriteReply":
                    CurrentView = new WriteReplyView(user, selectobject, this);
                    break;
                case "SelectNotice":
                    CurrentView = new SelectNoticeView(user, selectobject, this);
                    break;
                case "SelectWrittenPost":
                    CurrentView = new SelectWrittenPostView(selectobject, this);
                    break;
            }
        }

        //로그아웃
        public void LogOut(object parameter)
        {

            if (parameter is Window currentWindow)
            {
                MainWindow mw = new MainWindow();

                mw.Show();

                currentWindow.Close();
            }

        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
