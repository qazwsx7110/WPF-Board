using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.IO;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using Board.Repositorys;
using Board.ViewModels;

namespace Board.Views
{
    
    public partial class JoinWindow : Window
    {
       
        public JoinWindow()
        {
            InitializeComponent();

            this.DataContext = new JoinWindowViewModel();
        }
   
    }
}
