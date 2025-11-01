using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Windows;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Controls;
using Board.Repositorys;
using Board.Controllers;
using Board.Models;

namespace Board.ViewModels
{
    public class BoardViewModel : INotifyPropertyChanged
    {
        // 사용 controller 
        private BoardControllerInterface controller;

        //사용 claas
        private string className;

        private int startPage;
        private int listCount;
        private int pageNumber;
        private int totalPages;

        private string searchOrder;
        private string sortMean;
        private string searchMean;
        private string sortOrder;

        private ObservableCollection<object> loadList = new ObservableCollection<object>();
        private ObservableCollection<PageButton> pageButtons;

        public class PageButton
        {
            public int PageNumber { get; set; }
            public ICommand Command { get; set; }
        }

        public ObservableCollection<object> LoadList
        {
            get => loadList;
            set
            {
                loadList = value;
                OnPropertyChanged(nameof(LoadList));
            }
        }

        public ObservableCollection<PageButton> PageButtons
        {
            get => pageButtons;
            set
            {
                pageButtons = value;
                OnPropertyChanged(nameof(PageButtons));
            }
        }

        public string SearchOrder
        {
            get => searchOrder;
            set
            {
                if (searchOrder != value)
                {
                    searchOrder = value;
                    OnPropertyChanged(nameof(searchOrder));
                }
            }
        }

        public string SortMean
        {
            get => sortMean;
            set
            {
                if (sortMean != value)
                {
                    sortMean = value;
                    OnPropertyChanged(nameof(sortMean));
                }
            }
        }

        public string SearchMean
        {
            get => searchMean;
            set
            {
                if (searchMean != value)
                {
                    searchMean = value;
                    OnPropertyChanged(nameof(searchMean));
                }
            }
        }

        public string SortOrder
        {
            get => sortOrder;
            set
            {
                if (sortOrder != value)
                {
                    sortOrder = value;
                    OnPropertyChanged(nameof(sortOrder));
                }
            }
        }
       
        public ICommand SearchCommand { get; set; }
        public ICommand GoToPageCommand { get; set; }
        public ICommand PrevPageCommand { get; set; }
        public ICommand NextPageCommand { get; set; }

        public BoardViewModel(BoardControllerInterface controller, string className, string searchorder, string searchmean, string sortorder, string sortmean)
        {
            startPage = 1;
            pageNumber = 5;

            SearchOrder = searchorder;
            SortMean = sortmean;
            SearchMean = searchmean;
            SortOrder = sortorder;

            this.controller = controller;

            listCount = 10;

            totalPages = (this.controller.TotalCount(SearchOrder, SearchMean) + listCount - 1) / listCount;

            PageButtons = new ObservableCollection<PageButton>();

            SearchCommand = new RelayCommand(Seach);
            GoToPageCommand = new RelayCommand(GoToList);
            PrevPageCommand = new RelayCommand(_ => GoToPage(startPage - pageNumber), _ => startPage - pageNumber > 0);
            NextPageCommand = new RelayCommand(_ => GoToPage(startPage + pageNumber), _ => startPage + pageNumber <= totalPages);
            UpdatePageNumbers(startPage);

            this.className = className;

            //1페이지 리스트에 바인딩
            IEnumerable<object> viewList = this.controller.GridLoadList(searchOrder, searchMean, sortOrder, sortMean, 1);

            //클래스 이름으로 객체생성
            Type type = Type.GetType(this.className);

            if (type == null)
            {
                throw new ArgumentException("클래스를 찾을 수 없습니다: " + this.className);
            }

            foreach (object memberObj in viewList)
            {
                // 인스턴스 생성
                object viewModelObj = Activator.CreateInstance(type);

                // 인터페이스로 캐스팅
                if (viewModelObj is BoadViewModelInterface viewModelInstance)
                {
                    // 변환 메서드 호출
                    object result = viewModelInstance.ClassToViewModel(memberObj);

                    // 결과를 LoadList에 추가
                    LoadList.Add(result);
                }

                else
                {
                    throw new InvalidCastException($"클래스 변환 실패");
                }
            }

        }

        //조건 검색
        private void Seach(object parameter)
        {
            startPage = 1;
            pageNumber = 5;

            listCount = 10;

            totalPages = (controller.TotalCount(SearchOrder, SearchMean) + listCount - 1) / listCount;
            
            PageButtons = new ObservableCollection<PageButton>();

            SearchCommand = new RelayCommand(Seach);
            GoToPageCommand = new RelayCommand(GoToList);
            PrevPageCommand = new RelayCommand(_ => GoToPage(startPage - pageNumber), _ => startPage - pageNumber > 0);
            NextPageCommand = new RelayCommand(_ => GoToPage(startPage + pageNumber), _ => startPage + pageNumber <= totalPages);
            UpdatePageNumbers(startPage);

            LoadList = new ObservableCollection<object>();

            IEnumerable<object> viewList = this.controller.GridLoadList(searchOrder, searchMean, sortOrder, sortMean, 1);

            //클래스 이름으로 객체생성
            Type type = Type.GetType(this.className);

            if (type == null)
            {
                throw new ArgumentException("클래스를 찾을 수 없습니다: " + this.className);
            }

            foreach (object memberObj in viewList)
            {
                // 인스턴스 생성
                object viewModelObj = Activator.CreateInstance(type);

                // 인터페이스로 캐스팅
                if (viewModelObj is BoadViewModelInterface viewModelInstance)
                {
                    // 변환 메서드 호출
                    object result = viewModelInstance.ClassToViewModel(memberObj);

                    // 결과를 LoadList에 추가
                    LoadList.Add(result);
                }
                else
                {
                    throw new InvalidCastException($"클래스 변환 실패");
                }
            }
        }

        //페이지클릭시 리스트 바인딩
        private void GoToList(object parameter)
        {
            if (parameter is int pageNumber)
            {
                LoadList = new ObservableCollection<object>();

                IEnumerable<object> viewList = this.controller.GridLoadList(searchOrder, searchMean, sortOrder, sortMean, pageNumber);

                //클래스 이름으로 객체생성
                Type type = Type.GetType(this.className);

                if (type == null)
                {
                    throw new ArgumentException("클래스를 찾을 수 없습니다: " + this.className);
                }

                foreach (object memberObj in viewList)
                {
                    // 인스턴스 생성
                    object viewModelObj = Activator.CreateInstance(type);

                    // 인터페이스로 캐스팅
                    if (viewModelObj is BoadViewModelInterface viewModelInstance)
                    {
                        // 변환 메서드 호출
                        object result = viewModelInstance.ClassToViewModel(memberObj);

                        // 결과를 LoadList에 추가
                        LoadList.Add(result);
                    }
                    else
                    {
                        throw new InvalidCastException($"클래스 변환 실패");
                    }
                }

            }
           
        }

        //<<,>>버튼클릭시 버튼리스트갱신,리스트시작페이지이동
        private void GoToPage(int startPage)
        {         
            UpdatePageNumbers(startPage);

            LoadList = new ObservableCollection<object>();

            IEnumerable<object> viewList = this.controller.GridLoadList(searchOrder, searchMean, sortOrder, sortMean, startPage);

            //클래스 이름으로 객체생성
            Type type = Type.GetType(this.className);

            if (type == null)
            {
                throw new ArgumentException("클래스를 찾을 수 없습니다: " + this.className);
            }

            foreach (object memberObj in viewList)
            {
                // 인스턴스 생성
                object viewModelObj = Activator.CreateInstance(type);

                // 인터페이스로 캐스팅
                if (viewModelObj is BoadViewModelInterface viewModelInstance)
                {
                    // 변환 메서드 호출
                    object result = viewModelInstance.ClassToViewModel(memberObj);

                    // 결과를 LoadList에 추가
                    LoadList.Add(result);
                }
                else
                {
                    throw new InvalidCastException($"클래스 변환 실패");
                }
            }
        }

        //버튼페이지갱신
        private void UpdatePageNumbers(int ustartpage)
        {
            PageButtons.Clear();

            for (int i = ustartpage; i < ustartpage + pageNumber; i++)
            {
                if (i <= totalPages)
                {
                    PageButton pagebutton = new PageButton();
                    pagebutton.PageNumber = i;
                    pagebutton.Command = GoToPageCommand;
                    PageButtons.Add(pagebutton);                    
                }
            }
            OnPropertyChanged(nameof(PageButtons));
            startPage = ustartpage;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
