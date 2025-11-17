using DataAccess;
using System.Collections.Generic;

namespace Services
{
    public class PerformanceReviewService
    {
        private readonly PerformanceReviewDAO _dao = new PerformanceReviewDAO();

        public List<PerformanceReview> GetAll()
        {
            return _dao.GetAll();
        }

        public List<PerformanceReview> Filter(
            string? employeeId = null,
            DateOnly? fromDate = null,
            DateOnly? toDate = null,
            int? minScore = null,
            int? maxScore = null
        )
        {
            return _dao.Filter(employeeId, fromDate, toDate, minScore, maxScore);
        }

        public PerformanceReview? GetById(int id)
        {
            return _dao.GetById(id);
        }

        public void Add(PerformanceReview review)
        {
            _dao.Add(review);
        }

        public void Update(PerformanceReview review)
        {
            _dao.Update(review);
        }

        public void Delete(int id)
        {
            _dao.Delete(id);
        }
    }
}
