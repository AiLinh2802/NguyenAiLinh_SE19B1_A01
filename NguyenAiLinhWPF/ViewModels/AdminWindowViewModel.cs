using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace NguyenAiLinhWPF.ViewModels
{
    public class AdminWindowViewModel : INotifyPropertyChanged
    {
        // Thuộc tính lưu trữ ViewModel hiện tại đang được hiển thị
        private object _currentViewModel;
        public object CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                _currentViewModel = value;
                OnPropertyChanged();
            }
        }

        // Danh sách các tùy chọn Menu (để hiển thị Sidebar)
        public string[] MenuItems { get; } =
            { "Customer Management", "Room Management", "Report Statistics" };

        public AdminWindowViewModel()
        {
            // Màn hình mặc định khi khởi động
            CurrentViewModel = new Admin.CustomerManagementViewModel();
        }

        // Phương thức chuyển đổi màn hình
        public void Navigate(string viewName)
        {
            switch (viewName)
            {
                case "Customer Management":
                    CurrentViewModel = new Admin.CustomerManagementViewModel();
                    break;
                case "Room Management":
                    CurrentViewModel = new Admin.RoomManagementViewModel();
                    break;
                case "Report Statistics":
                    CurrentViewModel = new Admin.ReportViewModel();
                    break;
            }
        }

        // Cần thiết cho INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}