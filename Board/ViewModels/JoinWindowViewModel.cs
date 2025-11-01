using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Board.Repositorys;
using System.Windows.Input;
using System.Text.RegularExpressions;
using System.Windows;
using Microsoft.Win32;
using System.Windows.Media.Imaging;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Board.Controllers;
using Board.Views;

namespace Board.ViewModels
{
    public class JoinWindowViewModel : INotifyPropertyChanged
    {
        private MemberController memberController;

        private string originalPath;

        private string folderPath = @"C:\SavedImages";

        private string id;
        public string Id
        {
            get => id;
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged(nameof(Id));
                    idDuplicateCheck = "N";
                    ValidateId();
                }
            }
        }

        private string password;
        public string Password
        {
            get => password;
            set
            {
                if (password != value)
                {
                    password = value;
                    OnPropertyChanged(nameof(Password));
                    ValidatePassword();
                }
            }
        }

        private string name;
        public string Name
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged(nameof(Name));
                    ValidateName();
                }
            }
        }

        private string email;
        public string Email
        {
            get => email;
            set
            {
                if (email != value)
                {
                    email = value;
                    OnPropertyChanged(nameof(Email));
                    ValidateEmail();
                }
            }
        }

        private string account = "일반 사용자";
        public string Account
        {
            get => account;
            set
            {
                if (account != value)
                {
                    account = value;
                    OnPropertyChanged(nameof(Account));
                }
            }
        }

        private ImageSource photo;
        public ImageSource Photo
        {
            get => photo;
            set
            {
                if (photo != value)
                {
                    photo = value;
                    OnPropertyChanged(nameof(Photo));
                }
            }
        }

        private string idMessage;
        public string IdMessage
        {
            get => idMessage;
            set
            {
                if (idMessage != value)
                {
                    idMessage = value;
                    OnPropertyChanged(nameof(IdMessage));
                }
            }
        }

        private string passMessage;
        public string PassMessage
        {
            get => passMessage;
            set
            {
                if (passMessage != value)
                {
                    passMessage = value;
                    OnPropertyChanged(nameof(PassMessage));
                }
            }
        }

        private string nameMessage;
        public string NameMessage
        {
            get => nameMessage;
            set
            {
                if (nameMessage != value)
                {
                    nameMessage = value;
                    OnPropertyChanged(nameof(NameMessage));
                }
            }
        }

        private string emailMessage;
        public string EmailMessage
        {
            get => emailMessage;
            set
            {
                if (emailMessage != value)
                {
                    emailMessage = value;
                    OnPropertyChanged(nameof(EmailMessage));
                }
            }
        }

        private string idCheck="N";
        private string passWordCheck = "N";
        private string nameCheck = "N";
        private string emailCheck = "N";
        private string idDuplicateCheck = "N";

        public ICommand LoginCommand { get; }
        public ICommand UploadPhotoCommand { get; }
        public ICommand JoinCommand { get; }
        public ICommand CheckDuplicateIdCommand { get; }

        public JoinWindowViewModel()
        {
            memberController = new MemberController();

            UploadPhotoCommand = new RelayCommand(UploadPhoto);
            JoinCommand = new RelayCommand(Join);
            CheckDuplicateIdCommand = new RelayCommand(CheckDuplicateId);
            LoginCommand = new RelayCommand(Login);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        //프로필사진 업로드
        private void UploadPhoto(object parameter)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "이미지 파일 (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                originalPath = openFileDialog.FileName;
                BitmapImage bitmap = new BitmapImage(new Uri(originalPath));
                Photo = bitmap;
                OnPropertyChanged(nameof(Photo));
            }
        }

        //아이디 중복 체크
        private void CheckDuplicateId(object parameter)
        {
            if (idCheck.Equals("N"))
            {
                IdMessage = "입력은 한글 또는 영문만 가능하며, 1~10자여야 합니다.";
            }
            else
            {
                bool exists = memberController.IdDuplicateCheck(Id);
                IdMessage = exists ? "id가 중복됩니다." : "사용가능한 id입니다.";

                if (!exists) {
                    idDuplicateCheck = "Y";
                }

            }
            OnPropertyChanged(nameof(IdMessage));
        }

        //가입
        private void Join(object parameter)
        {
            if ((idCheck.Equals("Y") == true) && (passWordCheck.Equals("Y") == true) && (nameCheck.Equals("Y") == true) && (emailCheck.Equals("Y") == true)&& (idDuplicateCheck.Equals("Y") == true))
            {
                string fileName = originalPath != null
               ? $"{DateTime.Now:yyyyMMdd_HHmmss}{System.IO.Path.GetExtension(originalPath)}"
               : "none";

                bool success = memberController.JoinMember(Id, Password, Name, Email, Account, fileName);

                if (success)
                {
                    if (originalPath != null)
                    {
                        string savePath = System.IO.Path.Combine(folderPath, fileName);
                        File.Copy(originalPath, savePath, overwrite: false);
                    }

                    MessageBox.Show("회원가입에 성공하였습니다.", "Join");
        
                    if (parameter is Window currentWindow)
                    {
                        MainWindow mw = new MainWindow();

                        mw.Show();

                        currentWindow.Close();
                    }
                }
                else
                {
                    MessageBox.Show( "회원가입에 실패하였습니다.", "Join");
                }

            }
            else {

                MessageBox.Show("형식에 맞게 입력해주세요.", "오류");
                return;
            }
           
        }

        //로그인 화면으로
        private void Login(object parameter)
        {
            if (parameter is Window currentWindow)
            {
                MainWindow mw = new MainWindow();

                mw.Show();

                currentWindow.Close();
            }

        }

        //아이디 검증
        private void ValidateId()
        {
            if (!Regex.IsMatch(Id ?? "", "^[가-힣a-zA-Z]{1,10}$"))
            {
                IdMessage = "입력은 한글 또는 영문만 가능하며, 1~10자여야 합니다.";
                idCheck = "N";
                idDuplicateCheck = "N";
            }
            else
            {
                IdMessage = "입력이 유효합니다.";
                idCheck = "Y";
                idDuplicateCheck = "N";
            }

            OnPropertyChanged(nameof(IdMessage));
            OnPropertyChanged(nameof(idCheck));
            OnPropertyChanged(nameof(idDuplicateCheck));
        }

        //비밀번호 검증
        private void ValidatePassword()
        {
            if (!Regex.IsMatch(Password ?? "", "^(?=.*[A-Za-z])(?=.*\\d)(?=.*[!@#$%^&*]).{4,16}$"))
            {
                PassMessage = "입력은 영문,숫자,특수문자를 포함해야하며, 4~16자여야 합니다.";
                passWordCheck = "N";
            }
            else
            {
                PassMessage = "입력이 유효합니다.";
                passWordCheck = "Y";
            }

            OnPropertyChanged(nameof(PassMessage));
            OnPropertyChanged(nameof(passWordCheck));
        }

        //이름 검증
        private void ValidateName()
        {
            if (!Regex.IsMatch(Name ?? "", "^[A-Za-z][A-Za-z0-9]{6,20}$"))
            {
                NameMessage = "입력은 영문으로 시작하는 6~20자의 영문,숫자여야 합니다.";
                nameCheck = "N";
            }
            else
            {
                NameMessage = "입력이 유효합니다.";
                nameCheck = "Y";
            }

            OnPropertyChanged(nameof(NameMessage));
            OnPropertyChanged(nameof(nameCheck));
        }

        //이메일 검증
        private void ValidateEmail()
        {
            if (!Regex.IsMatch(Email ?? "", "^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$"))
            {
                EmailMessage = "입력은 이메일 형식이여야 합니다.";
                emailCheck = "N";
            }
            else
            {
                EmailMessage = "입력이 유효합니다.";
                emailCheck = "Y";
            }

            OnPropertyChanged(nameof(EmailMessage));
            OnPropertyChanged(nameof(emailCheck));
        }

        protected void OnPropertyChanged(string prop)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
