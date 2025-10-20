using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TempCollections.Pages
{
    /// <summary>
    /// Логика взаимодействия для UserFormPage.xaml
    /// </summary>
    public partial class UserFormPage : Page
    {
        private User _user;
        private ObservableCollection<User> _userList;
        private User? _originalUser;


        public UserFormPage(ObservableCollection<User> UserList, User? user = null)
        {
            
            _originalUser = user;

            _user = user == null ? new User() : new User
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Age = user.Age,
            };

            InitializeComponent();
            _userList = UserList;
            DataContext = _user;

        }

        private void BackButton(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void AddButton(object sender, RoutedEventArgs e)
        {
            if (_originalUser == null)
            {
                _userList.Add(_user);
                BackButton(sender, e);
                return;
            }
            _originalUser.Id = _user.Id;
            _originalUser.Name = _user.Name;
            _originalUser.Email = _user.Email;
            _originalUser.Age = _user.Age;
            BackButton(sender, e);

        }
    }
}
