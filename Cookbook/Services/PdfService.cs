using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Cookbook.Models;
using Cookbook.Models.Enums;
using System.Drawing;
using System.IO;

namespace Cookbook.Services
{
	public class PdfService : IPdfService
	{
		private CookbookModel _cookbook;

		static PdfService()
		{
			QuestPDF.Settings.License = LicenseType.Community;
		}

		public async Task<string> GenerateCookbookPdfAsync(CookbookModel cookbook)
		{
			_cookbook = cookbook;

			var fileName = $"{cookbook.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
			var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Cookbooks", fileName);

			Directory.CreateDirectory(Path.GetDirectoryName(filePath));

			Document.Create(container =>
			{
				SetupDocument(container, cookbook);

				// Створення обкладинки
				CreateCoverPage(container, cookbook);

				// Створення змісту (якщо потрібно)
				if (cookbook.TableOfContent != ContentsTable.None)
				{
					CreateTableOfContents(container, cookbook);
				}

				// Додавання контенту
				CreateContent(container, cookbook);

			}).GeneratePdf(filePath);

			return filePath;
		}

		public async Task PrintCookbookAsync(CookbookModel cookbook)
		{
			var pdfPath = await GenerateCookbookPdfAsync(cookbook);

			System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
			{
				FileName = pdfPath,
				UseShellExecute = true,
				Verb = "print"
			});
		}

		private void SetupDocument(IDocumentContainer container, CookbookModel cookbook)
		{
			container.Page(page =>
			{
				// Налаштування розміру сторінки
				SetPageSize(page, cookbook.PageSize);

				// Налаштування орієнтації
				if (cookbook.PageOrientation == PageOrientation.Landscape)
				{
					// QuestPDF автоматично обробляє landscape, коли ширина > висоти
				}

				// Налаштування полів
				SetPageMargins(page, cookbook.PageMargin);

				// Налаштування нумерації сторінок
				if (cookbook.PageNumber != PageNumbers.None)
				{
					SetupPageNumbers(page, cookbook.PageNumber);
				}
			});
		}

		private void SetPageSize(PageDescriptor page, string pageSize)
		{
			switch (pageSize)
			{
				case "Letter 8.5\" x 11\"":
					page.Size(PageSizes.Letter);
					break;
				case "A4 8.27\" x 11.69\"":
					page.Size(PageSizes.A4);
					break;
				case "A5 5.83\" x 8.27\"":
					page.Size(PageSizes.A5);
					break;
				default:
					page.Size(PageSizes.A4);
					break;
			}
		}

		private void SetPageMargins(PageDescriptor page, PageMargins margins)
		{
			float marginValue;

			switch (margins)
			{
				case PageMargins.Small:
					marginValue = 0.5f * 72; // 0.5 дюйма в пунктах
					break;
				case PageMargins.Medium:
					marginValue = 0.75f * 72; // 0.75 дюйма
					break;
				case PageMargins.Large:
					marginValue = 1.0f * 72; // 1.0 дюйм
					break;
				case PageMargins.ExtraLarge:
					marginValue = 1.5f * 72; // 1.5 дюйма
					break;
				default:
					marginValue = 1.0f * 72; // За замовчуванням 1 дюйм
					break;
			}

			page.Margin(marginValue);
		}

		private void SetupPageNumbers(PageDescriptor page, PageNumbers pageNumbers)
		{
			if (pageNumbers == PageNumbers.Included)
			{
				page.Footer().Height(20).AlignRight().Text(text =>
				{
					text.Span("Сторінка ");
					text.CurrentPageNumber();
					text.Span(" з ");
					text.TotalPages();
				});
			}
		}

		private void CreateCoverPage(IDocumentContainer container, CookbookModel cookbook)
		{
			container.Page(page =>
			{
				SetPageSize(page, cookbook.PageSize);
				SetPageMargins(page, cookbook.PageMargin);

				page.Content().PaddingTop(100).Column(column =>
				{
					// Заголовок
					column.Item().AlignCenter().Text(cookbook.Name)
						.FontSize(36).Bold().FontColor(Colors.Blue.Darken2);

					// Підзаголовок
					column.Item().PaddingTop(20).AlignCenter().Text("Збірник Рецептів")
						.FontSize(18).FontColor(Colors.Grey.Medium);

					// Дата створення
					column.Item().PaddingTop(40).AlignCenter().Text($"Створено {DateTime.Now:MMMM dd, yyyy}")
						.FontSize(12);

					// Декоративний елемент
					column.Item().PaddingTop(60).AlignCenter().Text("🍳")
						.FontSize(72).FontColor(Colors.Grey.Lighten2);
				});
			});
		}

		private void CreateTableOfContents(IDocumentContainer container, CookbookModel cookbook)
		{
			container.Page(page =>
			{
				SetPageSize(page, cookbook.PageSize);
				SetPageMargins(page, cookbook.PageMargin);

				page.Content().Column(column =>
				{
					column.Item().Text("Зміст").FontSize(24).Bold();
					column.Item().PaddingTop(20);

					var pageNumber = 3; // Починаємо з 3-ї сторінки
					foreach (var item in cookbook.Items.OrderBy(x => x.Order))
					{
						column.Item().Row(row =>
						{
							row.RelativeItem().Text(item.Title).FontSize(12);
							row.ConstantItem(50).AlignRight().Text(pageNumber.ToString()).FontSize(12);
						});

						column.Item().Border(1).BorderColor(Colors.Grey.Lighten3)
							.BorderBottom(0.5f).PaddingBottom(5);

						pageNumber++;
						if (item is RecipeCookbookItem)
							pageNumber++; // Рецепти можуть займати більше місця
					}
				});
			});
		}

		private void CreateContent(IDocumentContainer container, CookbookModel cookbook)
		{
			var items = cookbook.Items.OrderBy(x => x.Order).ToList();

			foreach (var item in items)
			{
				switch (item)
				{
					case ChapterCookbookItem chapter:
						CreateChapter(container, chapter);
						break;
					case RecipeCookbookItem recipe:
						CreateRecipe(container, recipe);
						break;
					case TextPageCookbookItem textPage:
						CreateTextPage(container, textPage);
						break;
				}
			}
		}

		private void CreateChapter(IDocumentContainer container, ChapterCookbookItem chapter)
		{
			container.Page(page =>
			{
				SetPageSize(page, _cookbook.PageSize);
				SetPageMargins(page, _cookbook.PageMargin);

				page.Content().Column(column =>
				{
					// Заголовок розділу
					column.Item().Text(chapter.Title)
						.FontSize(28).Bold().FontColor(Colors.Blue.Darken2);

					// Опис розділу
					if (!string.IsNullOrWhiteSpace(chapter.Description))
					{
						column.Item().PaddingTop(20).Text(chapter.Description)
							.FontSize(14);
					}
				});
			});
		}

		private void CreateRecipe(IDocumentContainer container, RecipeCookbookItem recipeItem)
		{
			var recipe = recipeItem.Recipe;

			container.Page(page =>
			{
				SetPageSize(page, _cookbook.PageSize);
				SetPageMargins(page, _cookbook.PageMargin);

				page.Content().Column(column =>
				{
					// Заголовок рецепту
					column.Item().Text(recipe.Name)
						.FontSize(24).Bold().FontColor(Colors.Green.Darken2);

					// Основна інформація
					CreateRecipeInfoTable(column.Item(), recipe);

					// Опис
					if (!string.IsNullOrWhiteSpace(recipe.Description))
					{
						column.Item().PaddingTop(10).Text(recipe.Description)
							.FontSize(12);
					}

					// Інгредієнти
					if (recipe.RecipeIngredients?.Any() == true)
					{
						column.Item().PaddingTop(20).Text("Інгредієнти:")
							.FontSize(16).Bold();

						foreach (var recipeIngredient in recipe.RecipeIngredients.OrderBy(ri => ri.Order))
						{
							string ingredientName = recipeIngredient.Ingredient?.Name ?? "Невідомий інгредієнт";
							string unit = string.IsNullOrEmpty(recipeIngredient.Unit) ? "" : $" {recipeIngredient.Unit}";
							string notes = string.IsNullOrEmpty(recipeIngredient.Notes) ? "" : $" ({recipeIngredient.Notes})";

							column.Item().PaddingTop(2).Text($"• {recipeIngredient.Quantity}{unit} {ingredientName}{notes}")
								.FontSize(12);
						}
					}

					// Інструкції
					if (recipe.InstructionSteps?.Any() == true)
					{
						column.Item().PaddingTop(20).Text("Інструкції:")
							.FontSize(16).Bold();

						var sortedSteps = recipe.InstructionSteps.OrderBy(s => s.StepNumber).ToList();
						foreach (var step in sortedSteps)
						{
							column.Item().PaddingTop(5).Text($"{step.StepNumber}. {step.Description}")
								.FontSize(12);
						}
					}

					// Додати зображення якщо є
					if (recipe.Photos?.Any() == true)
					{
						var mainPhoto = recipe.Photos.OrderBy(p => p.Order).FirstOrDefault();
						if (mainPhoto != null && !string.IsNullOrWhiteSpace(mainPhoto.FilePath) && File.Exists(mainPhoto.FilePath))
						{
							try
							{
								column.Item().PaddingTop(20).AlignCenter()
									.Height(200).Image(mainPhoto.FilePath);
							}
							catch (Exception ex)
							{
								Console.WriteLine($"Помилка при вставці зображення {mainPhoto.FilePath}: {ex.Message}");
							}
						}
					}
				});
			});
		}

		private void CreateRecipeInfoTable(IContainer column, Recipe recipe)
		{
			column.PaddingTop(10).Table(table =>
			{
				table.ColumnsDefinition(columns =>
				{
					columns.ConstantColumn(100);
					columns.RelativeColumn();
					columns.ConstantColumn(100);
					columns.RelativeColumn();
				});

				// Перший рядок
				table.Cell().Border(1).BorderColor(Colors.Grey.Lighten1)
					.Padding(5).Text("Категорія:").Bold();
				table.Cell().Border(1).BorderColor(Colors.Grey.Lighten1)
					.Padding(5).Text(string.Join(", ", recipe.RecipeCategories.Select(rc => rc.Category?.Name ?? "Невідома")));
				table.Cell().Border(1).BorderColor(Colors.Grey.Lighten1)
					.Padding(5).Text("Порцій:").Bold();
				table.Cell().Border(1).BorderColor(Colors.Grey.Lighten1)
					.Padding(5).Text(recipe.Servings?.ToString() ?? "N/A");

				// Другий рядок
				table.Cell().Border(1).BorderColor(Colors.Grey.Lighten1)
					.Padding(5).Text("Час підготовки:").Bold();
				table.Cell().Border(1).BorderColor(Colors.Grey.Lighten1)
					.Padding(5).Text(recipe.PrepTime ?? "N/A");
				table.Cell().Border(1).BorderColor(Colors.Grey.Lighten1)
					.Padding(5).Text("Час приготування:").Bold();
				table.Cell().Border(1).BorderColor(Colors.Grey.Lighten1)
					.Padding(5).Text(recipe.CookTime ?? "N/A");
			});
		}

		private void CreateTextPage(IDocumentContainer container, TextPageCookbookItem textPage)
		{
			container.Page(page =>
			{
				SetPageSize(page, _cookbook.PageSize);
				SetPageMargins(page, _cookbook.PageMargin);

				page.Content().Column(column =>
				{
					// Заголовок
					column.Item().Text(textPage.Title)
						.FontSize(20).Bold().FontColor(Colors.Orange.Darken2);

					// Контент
					column.Item().PaddingTop(20).Text(textPage.Content)
						.FontSize(12);
				});
			});
		}
	}
}