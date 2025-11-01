using Board.Controllers;
using Board.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Board.ViewModels
{
    class MemberListViewModel : INotifyPropertyChanged
    {
        private string folderPath = @"C:\SavedImages";

        private ContentViewModel contentViewModel;

        private MemberController memberController;

        private PostBoardController postBoardController;

        //회원리스트 viewmodel 바인딩
        private BoardViewModel memberBoardViewModel;

        public BoardViewModel MemberBoardViewModel
        {
            get => memberBoardViewModel;
            set
            {
                memberBoardViewModel = value;
                OnPropertyChanged(nameof(MemberBoardViewModel));
            }
        }

        //작성글 리스트 viewmodel 바인딩
        private BoardViewModel writtenPostBoardViewModel;

        public BoardViewModel WrittenPostBoardViewModel
        {
            get => writtenPostBoardViewModel;
            set
            {
                writtenPostBoardViewModel = value;
                OnPropertyChanged(nameof(WrittenPostBoardViewModel));
            }
        }

        //선택한 회원 정보 viewmodel 바인딩
        private MemberViewModel selectedMember;

        public MemberViewModel SelectedMember
        {
            get => selectedMember;
            set
            {
                BitmapImage Thumbnail = new BitmapImage();
                //회원 선택시 이미지 썸네일 변경
                if (value!=null) {

                    string imagePath = System.IO.Path.Combine(folderPath, value.Profile);

                    if (File.Exists(imagePath))
                    {
                        BitmapImage bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();

                        SelectedMemberThumbnail = bitmap;

                    }

                    else
                    {
                        SelectedMemberThumbnail = null;
                    }

                    //작성글 게시판 바인딩
                    WrittenPostBoardViewModel = new BoardViewModel(postBoardController, "Board.ViewModels.WrittenPostViewModel", "member_no", value.MemberNo.ToString(), "ASC", "write_date");
                }                

                selectedMember = value;
                OnPropertyChanged(nameof(SelectedMember));
            }
        }

        //선택한 회원 이미지
        private BitmapImage selectedMemberThumbnail;

        public BitmapImage SelectedMemberThumbnail
        {
            get => selectedMemberThumbnail;
            set
            {
                selectedMemberThumbnail = value;
                OnPropertyChanged(nameof(SelectedMemberThumbnail));
            }
        }

        public ICommand MemberSelectCommand { get; set; }

        public MemberListViewModel(Member user, ContentViewModel contentViewmodel)
        {
            this.contentViewModel = contentViewmodel;

            memberController = new MemberController();

            MemberBoardViewModel = new BoardViewModel(memberController, "Board.ViewModels.MemberViewModel", "id", "", "ASC", "join_date");

            postBoardController = new PostBoardController();
         
        }

        //작성글로 이동
        public void GoSelectWrittenPost(object selectedWrittenPost)
        {
            WrittenPostViewModel writtenPostViewModel = selectedWrittenPost as WrittenPostViewModel;

            if (writtenPostViewModel.Deleted.Equals("N"))
            {
                contentViewModel.ChangePostView("SelectWrittenPost", writtenPostViewModel);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
