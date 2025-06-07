using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Prism.Commands;
using Prism.Mvvm;

namespace Cookbook.ViewModels
{
	public enum RecipeLayoutType
	{
		SingleColumn,
		TwoColumn,
		Card,
		Magazine,
		FullPage,
		Minimalist
	}

	public class RecipeLayoutSelectionViewModel : BindableBase, IDialogAware
	{
		private RecipeLayoutType? _selectedLayout;
		private DialogCloseListener _requestClose;

		public RecipeLayoutSelectionViewModel()
		{
			OnLayoutSelected = new DelegateCommand<object>(SelectLayout);
			Apply = new DelegateCommand(ApplyLayout, CanApplyLayout);
			Cancel = new DelegateCommand(CancelSelection);
		}

		#region Properties

		public RecipeLayoutType? SelectedLayout
		{
			get => _selectedLayout;
			set
			{
				SetProperty(ref _selectedLayout, value);
				RaisePropertyChanged(nameof(HasSelectedLayout));
				Apply.RaiseCanExecuteChanged();
			}
		}

		public bool HasSelectedLayout => SelectedLayout.HasValue;

		#endregion

		#region Commands

		public DelegateCommand<object> OnLayoutSelected { get; }
		public DelegateCommand Apply { get; }
		public DelegateCommand Cancel { get; }

		#endregion

		#region Command Methods

		private void SelectLayout(object parameter)
		{
			if (parameter is System.Windows.FrameworkElement element)
			{
				var tag = element.Tag?.ToString();
				if (Enum.TryParse<RecipeLayoutType>(tag, out var layoutType))
				{
					SelectedLayout = layoutType;
				}
			}
		}

		private void ApplyLayout()
		{
			if (SelectedLayout.HasValue)
			{
				var parameters = new DialogParameters
				{
					{ "SelectedLayout", SelectedLayout.Value }
				};
				//todo
				RequestClose?.Invoke(new DialogResult(ButtonResult.OK));
			}
		}

		private bool CanApplyLayout()
		{
			return HasSelectedLayout;
		}

		private void CancelSelection()
		{
			RequestClose?.Invoke(new DialogResult(ButtonResult.Cancel));
		}

		#endregion

		#region IDialogAware Implementation

		public string Title => "Оберіть макет сторінки рецепту";

		public event Action<IDialogResult> RequestClose;

		public bool CanCloseDialog()
		{
			return true;
		}

		public void OnDialogClosed()
		{
			// Cleanup if needed
		}

		public void OnDialogOpened(IDialogParameters parameters)
		{
			// Initialize with any passed parameters if needed
			if (parameters?.ContainsKey("DefaultLayout") == true)
			{
				var defaultLayout = parameters.GetValue<RecipeLayoutType>("DefaultLayout");
				SelectedLayout = defaultLayout;
			}
		}

		DialogCloseListener IDialogAware.RequestClose => _requestClose;

		#endregion

		#region Helper Methods

		/// <summary>
		/// Gets the display name for a layout type in Ukrainian
		/// </summary>
		public string GetLayoutDisplayName(RecipeLayoutType layoutType)
		{
			return layoutType switch
			{
				RecipeLayoutType.SingleColumn => "Один стовпець",
				RecipeLayoutType.TwoColumn => "Два стовпці",
				RecipeLayoutType.Card => "Картковий стиль",
				RecipeLayoutType.Magazine => "Журнальний стиль",
				RecipeLayoutType.FullPage => "На всю сторінку",
				RecipeLayoutType.Minimalist => "Мінімалістичний",
				_ => layoutType.ToString()
			};
		}

		/// <summary>
		/// Gets the description for a layout type in Ukrainian
		/// </summary>
		public string GetLayoutDescription(RecipeLayoutType layoutType)
		{
			return layoutType switch
			{
				RecipeLayoutType.SingleColumn => "Класичний вертикальний макет",
				RecipeLayoutType.TwoColumn => "Зображення ліворуч, інгредієнти праворуч",
				RecipeLayoutType.Card => "Рецепт у вигляді картки з рамкою",
				RecipeLayoutType.Magazine => "Компактний макет як у журналі",
				RecipeLayoutType.FullPage => "Великі зображення та текст на всю сторінку",
				RecipeLayoutType.Minimalist => "Чистий дизайн з багато білого простору",
				_ => string.Empty
			};
		}

		#endregion
	}
}