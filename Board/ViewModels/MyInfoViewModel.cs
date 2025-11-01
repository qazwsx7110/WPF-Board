using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows.Input;
using Board.Repositorys;
using System.Windows.Media.Imaging;
using System.IO;
using Microsoft.Win32;
using Board.Controllers;
using Board.Models;

namespace Board.ViewModels
{
    class MyInfoViewModel : INotifyPropertyChanged
    {
        private string folderPath = @"C:\SavedImages";

        private ContentViewModel contentViewModel;

        private MemberController memberController;

        //원래 회원 정보
        private Member user;
        public Member User
        {
            get => user;
            set
            {
                if (user != value)
                {
                    user = value;
                    OnPropertyChanged(nameof(User));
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

        private DateTime joinDate;
        public DateTime JoinDate
        {
            get => joinDate;
            set
            {
                if (joinDate != value)
                {
                    joinDate = value;
                    OnPropertyChanged(nameof(JoinDate));
                }
            }
        }


        private BitmapImage profile;

        public BitmapImage Profile
        {
            get => profile;
            set
            {
                if (profile != value)
                {
                    profile = value;
                    OnPropertyChanged(nameof(Profile));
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

        private string nameCheck = "Y";
        private string passWordCheck = "Y";
        private string emailCheck = "Y";
        private string profileChangeCheck = "N";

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

        }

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

        }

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

        }

        public ICommand UpdateCommand { get; set; }
        public ICommand ResetCommand { get; set; }
        public ICommand LeaveCommand { get; set; }
        public ICommand ProfileCommand { get; set; }

        public MyInfoViewModel(ContentViewModel contentViewModel)
        {
            this.contentViewModel = contentViewModel;

            memberController = new MemberController();

            User = this.contentViewModel.user;
            Name = User.Name;
            Password = User.PassWord;
            Email = User.Email;
            JoinDate = User.JoinDate;
            string imagePath = Path.Combine(folderPath, User.Profile);

            try
            {
                if (File.Exists(imagePath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                    bitmap.EndInit();
                    bitmap.Freeze(); // UI 외부 스레드에서 사용 가능하게

                    Profile = bitmap; // 새로 생성된 BitmapImage를 Profile에 할당
                }

                else
                {
                    Profile = null;
                }
            }

            catch (Exception ex)
            {
                Profile = null;
            }

            UpdateCommand = new RelayCommand(UpdateMember);
            ResetCommand = new RelayCommand(Reset);
            LeaveCommand = new RelayCommand(LeaveMember);
            ProfileCommand =  new RelayCommand(UploadProfile);
        }

        //회원정보 업데이트 
        private void UpdateMember(object obj)
        {
            if (nameCheck.Equals("Y") && passWordCheck.Equals("Y") && emailCheck.Equals("Y"))
            {
                bool result=true;
                String storedfilename="";

                if (profileChangeCheck.Equals("Y"))
                {
                    storedfilename = $"{DateTime.Now:yyyyMMdd_HHmmss}_{System.IO.Path.GetFileName(Profile.UriSource.LocalPath)}";
                    result = memberController.UpdateMember(User.Id, Name, Password, Email, storedfilename);
                }

                else
                {
                    result = memberController.UpdateMember(User.Id, Name, Password, Email, User.Profile);
                }
                

                if (result)
                {
                    MessageBox.Show("회원정보를 수정하였습니다.", "Update");
                    
                    //이미지저장
                    if (profileChangeCheck.Equals("Y"))
                    {
                        try
                        {
                            string savePath = Path.Combine(folderPath, storedfilename);

                            BitmapImage bitmapImage = Profile;

                            // BitmapImage를 BitmapEncoder를 이용해 저장
                            using (FileStream fileStream = new FileStream(savePath, FileMode.Create))
                            {
                                // PngBitmapEncoder 사용 
                                PngBitmapEncoder encoder = new PngBitmapEncoder();
                                encoder.Frames.Add(BitmapFrame.Create(bitmapImage));
                                encoder.Save(fileStream);
                            }
                            string deletePath = Path.Combine(folderPath, User.Profile);

                            if (File.Exists(deletePath))
                            {
                                File.Delete(deletePath);
                            }

                            try
                            {
                                if (File.Exists(savePath))
                                {
                                    var bitmap = new BitmapImage();
                                    bitmap.BeginInit();
                                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                                    bitmap.UriSource = new Uri(savePath, UriKind.Absolute);
                                    bitmap.EndInit();
                                    bitmap.Freeze(); 

                                    Profile = bitmap; // 새로 생성된 BitmapImage를 Profile에 할당
                                }
                                else
                                {
                                    Profile = null;
                                }
                            }
                            catch (Exception ex)
                            {


                            }
                        }
                        catch (Exception ex)
                        {

                            
                        }
                    }

                    else
                    {
                        result = memberController.UpdateMember(User.Id, Name, Password, Email, User.Profile);
                    }

                    User = memberController.LoginMember(User.Id, Password);

                    contentViewModel.UpdateUserInfo(User);
                }
                else
                {
                    MessageBox.Show("회원정보수정에 실패하였습니다.", "Update");
                }
            }
            else
            {
                MessageBox.Show("양식에 맞게 써주세요.", "Update");
            }

        }

        //회원탈퇴
        private void LeaveMember(object obj)
        {
            bool result = memberController.LeaveMember(User.Id, User.Profile);

            if (result)
            {
                MessageBox.Show("회원탈퇴하였습니다.", "Leave");

                contentViewModel.LogOut("");
            }
            else
            {
                MessageBox.Show("회원탈퇴에 실패하였습니다.", "Faile");
            }
        }

        //프로필 변경
        private void UploadProfile(object obj)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image files (*.jpg, *.jpeg, *.png, *.bmp)|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Select Profile Image"
            };

            bool? result = openFileDialog.ShowDialog();

            if (result == true)
            {
                string imagePath = openFileDialog.FileName;

                try
                {
                    if (File.Exists(imagePath))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                        bitmap.EndInit();
                        bitmap.Freeze(); // UI 외부 스레드에서 사용 가능하게

                        Profile = bitmap; // 새로 생성된 BitmapImage를 Profile에 할당

                        profileChangeCheck = "Y";
                    }
                    else
                    {
                        Profile = null;
                    }
                }
                catch (Exception ex)
                {
                    // 로그 또는 사용자에게 알림
                    Profile = null;
                }
            }

        }

        //초기화
        private void Reset(object obj)
        {
           
            Name = User.Name;
            Password= User.PassWord;
            Email = User.Email;

        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
