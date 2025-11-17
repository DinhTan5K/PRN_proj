using DataAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;

namespace HRManagerApp
{
    public partial class PerformanceReviewWindow : Window
    {
        private HrmanagementDbContext _db = new HrmanagementDbContext();

        public PerformanceReviewWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            ReviewGrid.ItemsSource = _db.PerformanceReviews
              .Include(x => x.Employee)
            .OrderByDescending(x => x.ReviewDate)
            .ToList();
        }

        private void Filter_Click(object sender, RoutedEventArgs e)
        {
            var query = _db.PerformanceReviews.Include(x => x.Employee).AsQueryable();

            // --- Filter by Employee Name ---
            if (!string.IsNullOrWhiteSpace(FilterName.Text))
                query = query.Where(x => x.Employee.FullName.Contains(FilterName.Text));

            // --- Filter Reviewer ---
            if (!string.IsNullOrWhiteSpace(FilterReviewer.Text))
                query = query.Where(x => x.Reviewer.Contains(FilterReviewer.Text));

            // --- Score From ---
            if (int.TryParse(FilterScoreFrom.Text, out int scoreFrom))
                query = query.Where(x => x.Score >= scoreFrom);

            // --- Score To ---
            if (int.TryParse(FilterScoreTo.Text, out int scoreTo))
                query = query.Where(x => x.Score <= scoreTo);

            // --- Date From (DateOnly) ---
            if (FilterDateFrom.SelectedDate != null)
            {
                var df = DateOnly.FromDateTime(FilterDateFrom.SelectedDate.Value);
                query = query.Where(x => x.ReviewDate >= df);
            }

            // --- Date To (DateOnly) ---
            if (FilterDateTo.SelectedDate != null)
            {
                var dt = DateOnly.FromDateTime(FilterDateTo.SelectedDate.Value);
                query = query.Where(x => x.ReviewDate <= dt);
            }

            ReviewGrid.ItemsSource = query.ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var w = new AddEditReviewWindow(null); // null = thêm mới
            if (w.ShowDialog() == true)
                LoadData();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var selected = ReviewGrid.SelectedItem as PerformanceReview;
            if (selected == null)
            {
                MessageBox.Show("Please select a review to edit.");
                return;
            }

            var w = new AddEditReviewWindow(selected); // truyền review để sửa
            if (w.ShowDialog() == true)
                LoadData();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var selected = ReviewGrid.SelectedItem as PerformanceReview;
            if (selected == null)
            {
                MessageBox.Show("Please select a review to delete.");
                return;
            }

            if (MessageBox.Show("Delete this review?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _db.PerformanceReviews.Remove(selected);
                _db.SaveChanges();
                LoadData();
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}
