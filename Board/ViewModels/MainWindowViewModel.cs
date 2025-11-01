using Board.Controllers;
using Board.Models;
using Board.Repositorys;
using Board.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Board.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
      
        private MemberController memberController;

        public ICommand JoinCommand { get; }

        public MainWindowViewModel()
        {
            memberController = new MemberController();

            JoinCommand = new RelayCommand(Join);
        }

        //로그인
        public void Login(Window window,string id,string passWord)
        {
            Member member = memberController.LoginMember(id, passWord);

            if (member != null)
            {             
                var cw = new ContectWindow(member);
                cw.Show();
                window.Close();
             
            }
            else
            {
                MessageBox.Show("로그인에 실패하였습니다.", "Fail");
            }
        }

        //가입창으로
        private void Join(object parameter)
        {
            var jw = new JoinWindow();
            jw.Show();

            if (parameter is Window currentWindow)
            {
                currentWindow.Close();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
