using DataAccess;
using System;
using System.Linq;
using System.Windows;

namespace HRManagerApp
{
    public partial class AddEditReviewWindow : Window
    {
        private readonly HrmanagementDbContext _context;
        private readonly PerformanceReview? _review;

        public AddEditReviewWindow(PerformanceReview? review)
        {
            InitializeComponent();
            _context = new HrmanagementDbContext();
            _review = review;

            // Load danh sách nhân viên
            var employees = _context.Employees
                                    .Select(e => new { e.EmployeeId, e.FullName })
                                    .ToList();

            EmployeeBox.ItemsSource = employees;
            EmployeeBox.DisplayMemberPath = "FullName";
            EmployeeBox.SelectedValuePath = "EmployeeId";

            if (_review != null)
            {
                // Load dữ liệu review nếu edit
                EmployeeBox.SelectedValue = _review.EmployeeId;
                ReviewerBox.Text = _review.Reviewer;
                ScoreBox.Text = _review.Score?.ToString() ?? "";
                CommentsBox.Text = _review.Comments;
                ResultBox.Text = _review.Result;
            }
            else
            {
                // Mặc định chọn nhân viên đầu tiên nếu thêm mới
                if (EmployeeBox.Items.Count > 0)
                    EmployeeBox.SelectedIndex = 0;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeeBox.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên.");
                return;
            }

            if (!int.TryParse(ScoreBox.Text, out int score) || score < 1 || score > 10)
            {
                MessageBox.Show("Score phải là số từ 1 đến 10.");
                return;
            }

            if (_review == null)
            {
                // Thêm mới
                var newReview = new PerformanceReview
                {
                    EmployeeId = EmployeeBox.SelectedValue.ToString(),
                    Reviewer = ReviewerBox.Text,
                    Score = score,
                    Comments = CommentsBox.Text,
                    Result = ResultBox.Text,
                    ReviewDate = System.DateOnly.FromDateTime(DateTime.Now)
                };
                _context.PerformanceReviews.Add(newReview);
            }
            else
            {
                // Cập nhật review hiện tại
                _review.EmployeeId = EmployeeBox.SelectedValue.ToString();
                _review.Reviewer = ReviewerBox.Text;
                _review.Score = score;
                _review.Comments = CommentsBox.Text;
                _review.Result = ResultBox.Text;

                if (!_context.PerformanceReviews.Local.Contains(_review))
                    _context.PerformanceReviews.Attach(_review);

                _context.Entry(_review).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            }

            _context.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
