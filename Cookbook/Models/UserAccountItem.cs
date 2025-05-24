using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace Cookbook.Models
{
    public class UserAccountItem : BindableBase
    {
	    private User _user;
	    public User User
	    {
			get => _user;
			set => SetProperty(ref _user, value);
	    }

	    private string _displayName;
		public string DisplayName
		{
			get => _displayName;
			set => SetProperty(ref _displayName, value);
		}

	    private BitmapImage _avatarSource;
		public BitmapImage AvatarSource
		{
			get => _avatarSource;
			set => SetProperty(ref _avatarSource, value);
		}
	}
}
