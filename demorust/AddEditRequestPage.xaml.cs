using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using demorust.model;

namespace demorust
{
    public partial class AddEditRequestPage : Page
    {
        private super_puper_demoEntities1 _context;
        private long? _editRequestId;
        private Partner_products_request _currentRequest;

        public AddEditRequestPage(long? requestId = null)
        {
            InitializeComponent();
            _context = super_puper_demoEntities1.GetContext();
            _editRequestId = requestId;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                PartnerComboBox.ItemsSource = _context.Partners.ToList();
                ProductComboBox.ItemsSource = _context.Products.ToList();

                ProductComboBox.SelectionChanged += (s, e) => UpdateProductInfo();
                AmountTextBox.TextChanged += (s, e) => CalculateTotalCost();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateProductInfo()
        {
            if (ProductComboBox.SelectedItem is Products selectedProduct)
            {
                ProductInfoText.Text = $"Артикул: {selectedProduct.Article}";
                ProductPriceText.Text = $"Цена: {selectedProduct.Minimum_cost_for_a_partner} руб.";
                CalculateTotalCost();
            }
        }

        private void CalculateTotalCost()
        {
            if (ProductComboBox.SelectedItem is Products selectedProduct &&
                !string.IsNullOrEmpty(AmountTextBox.Text) &&
                int.TryParse(AmountTextBox.Text, out int amount))
            {
                if (decimal.TryParse(selectedProduct.Minimum_cost_for_a_partner, out decimal price))
                {
                    decimal total = price * amount;
                    TotalCostTextBlock.Text = total.ToString("N2") + " руб.";
                }
            }
            else
            {
                TotalCostTextBlock.Text = "0.00 руб.";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (PartnerComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите партнера", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (ProductComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите продукт", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!int.TryParse(AmountTextBox.Text, out int amount) || amount <= 0)
                {
                    MessageBox.Show("Введите корректное количество", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var partner = (Partners)PartnerComboBox.SelectedItem;
                var product = (Products)ProductComboBox.SelectedItem;

                if (_editRequestId.HasValue)
                {
                    // Обновление существующей заявки
                    _currentRequest.Partner_Id = partner.Partner_INN;
                    _currentRequest.Products_Id = product.Products_Id;
                    _currentRequest.ProductAmount = amount.ToString();
                }
                else
                {
                    // Создание новой заявки
                    var newRequest = new Partner_products_request
                    {
                        request_Id = GetNextRequestId(),
                        Partner_Id = partner.Partner_INN,
                        Products_Id = product.Products_Id,
                        ProductAmount = amount.ToString()
                    };
                    _context.Partner_products_request.Add(newRequest);
                }

                _context.SaveChanges();
                MessageBox.Show("Заявка сохранена успешно!", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private long GetNextRequestId()
        {
            var maxId = _context.Partner_products_request.Max(r => (long?)r.request_Id) ?? 0;
            return maxId + 1;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}