using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DataAccess
{
    public class PerformanceReviewDAO
    {
        // GET ALL
        public List<PerformanceReview> GetAll()
        {
            using var db = new HrmanagementDbContext();
            return db.PerformanceReviews
                     .Include(r => r.Employee)
                     .ToList();
        }

        // FILTER
        public List<PerformanceReview> Filter(
            string? employeeId,
            DateOnly? fromDate,
            DateOnly? toDate,
            int? minScore,
            int? maxScore
        )
        {
            using var db = new HrmanagementDbContext();

            var q = db.PerformanceReviews
                     .Include(r => r.Employee)
                     .AsQueryable();

            if (!string.IsNullOrWhiteSpace(employeeId))
                q = q.Where(r => r.EmployeeId.Contains(employeeId));

            if (fromDate.HasValue)
                q = q.Where(r => r.ReviewDate >= fromDate.Value);

            if (toDate.HasValue)
                q = q.Where(r => r.ReviewDate <= toDate.Value);

            if (minScore.HasValue)
                q = q.Where(r => r.Score >= minScore.Value);

            if (maxScore.HasValue)
                q = q.Where(r => r.Score <= maxScore.Value);

            return q.ToList();
        }

        // GET BY ID
        public PerformanceReview? GetById(int id)
        {
            using var db = new HrmanagementDbContext();

            return db.PerformanceReviews
                     .Include(r => r.Employee)
                     .FirstOrDefault(r => r.ReviewId == id);
        }

        // ADD
        public void Add(PerformanceReview review)
        {
            using var db = new HrmanagementDbContext();
            db.PerformanceReviews.Add(review);
            db.SaveChanges();
        }

        // UPDATE
        public void Update(PerformanceReview review)
        {
            using var db = new HrmanagementDbContext();
            db.PerformanceReviews.Update(review);
            db.SaveChanges();
        }

        // DELETE
        public void Delete(int id)
        {
            using var db = new HrmanagementDbContext();
            var review = db.PerformanceReviews.Find(id);
            if (review != null)
            {
                db.PerformanceReviews.Remove(review);
                db.SaveChanges();
            }
        }
    }
}
