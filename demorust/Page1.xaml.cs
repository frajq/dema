using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using demorust.model;

namespace demorust
{
    public partial class Page1 : Page
    {
        private super_puper_demoEntities1 _context;

        public Page1()
        {
            InitializeComponent();
            _context = super_puper_demoEntities1.GetContext();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var requests = _context.Partner_products_request
                    .Include("Partners")
                    .Include("Products")
                    .ToList();

                var viewModel = requests
                    .GroupBy(r => r.request_Id)
                    .Select(group => new RequestViewModel
                    {
                        RequestId = group.Key,
                        PartnerName = group.First().Partners?.Partner_name ?? "Неизвестно",
                        PartnerType = group.First().Partners?.Partner_Type ?? "",
                        PartnerAddress = group.First().Partners?.Legal_address_of_the_partner ?? "",
                        PartnerPhone = FormatPhone(group.First().Partners?.Partner_s_phone_number),
                        PartnerRating = $"Рейтинг: {group.First().Partners?.Rating ?? "0"}",
                        ProductCount = group.Count(),
                        TotalCost = CalculateTotalCost(group.ToList())
                    })
                    .ToList();

                RequestsItemsControl.ItemsSource = viewModel;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string FormatPhone(string phone)
        {
            if (string.IsNullOrEmpty(phone)) return "+7 ";

            // Простой формат телефона
            if (phone.Length >= 11)
            {
                return $"+7 {phone.Substring(1, 3)} {phone.Substring(4, 3)} {phone.Substring(7, 2)} {phone.Substring(9)}";
            }
            return $"+7 {phone}";
        }

        private decimal CalculateTotalCost(List<Partner_products_request> requests)
        {
            decimal total = 0;
            foreach (var request in requests)
            {
                if (request.Products != null && decimal.TryParse(request.Products.Minimum_cost_for_a_partner, out decimal price))
                {
                    if (int.TryParse(request.ProductAmount, out int amount))
                    {
                        total += price * amount;
                    }
                }
            }
            return total;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var addPage = new AddEditRequestPage();
            NavigationService?.Navigate(addPage);
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            // Можно добавить логику выбора заявки для редактирования
            MessageBox.Show("Выберите заявку для редактирования", "Информация",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
    }

    // ViewModel для отображения заявок
    public class RequestViewModel
    {
        public long RequestId { get; set; }
        public string PartnerName { get; set; }
        public string PartnerType { get; set; }
        public string PartnerTypeName => $"# {PartnerType}";
        public string PartnerAddress { get; set; }
        public string PartnerPhone { get; set; }
        public string PartnerRating { get; set; }
        public int ProductCount { get; set; }
        public decimal TotalCost { get; set; }
    }
}