using DataAccess;
using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Services
{
    public class AICommandService
    {
        private readonly GeminiService _ai = new GeminiService();

        public async Task<string> ExecuteCommand(string input)
        {
            string prompt = @$"
Trả về JSON THUẦN (không giải thích, không mô tả).

Employee model BẮT BUỘC chỉ dùng các field sau:

- EmployeeId (string)
- FullName (string)
- Gender (string)
- Email (string)
- Phone (string)
- Address (string)
- DateOfBirth (yyyy-MM-dd)
- HireDate (yyyy-MM-dd)
- DepartmentId (int)
- RoleId (int)
- BranchId (int)

Tuyệt đối KHÔNG dùng: DepartmentName, RoleName, BranchName.

Nếu người dùng KHÔNG cung cấp EmployeeId:
→ TRẢ EmployeeId = null
→ KHÔNG được tự tạo EmployeeId
→ KHÔNG được đoán EmployeeId.

Ví dụ thêm nhân viên hợp lệ:
{{
  ""action"": ""add"",
  ""data"": {{
    ""EmployeeId"": null,
    ""FullName"": ""Nguyen Van A"",
    ""Gender"": ""Nam"",
    ""Email"": ""a@gmail.com"",
    ""Phone"": ""0900000000"",
    ""Address"": ""HN"",
    ""DateOfBirth"": ""1999-05-21"",
    ""HireDate"": ""2022-11-20"",
    ""DepartmentId"": 1,
    ""RoleId"": 2,
    ""BranchId"": 1
  }}
}}

Ví dụ xóa nhân viên:
{{ ""action"": ""delete"", ""id"": ""E003"" }}

Ví dụ sửa:
{{ ""action"": ""update"", ""id"": ""E003"", ""field"": ""Email"", ""value"": ""xyz@gmail.com"" }}

Nếu không hợp lệ:
{{ ""action"": ""none"" }}

Câu người dùng: ""{input}""
";
    


            string aiText = await _ai.AskAsync(prompt);

            // 1) Tách JSON an toàn
            string json = ExtractJson(aiText);

            if (json == null)
                return "❌ AI không trả JSON hợp lệ:\n" + aiText;

            JsonDocument doc;

            // 2) Parse JSON an toàn (không crash)
            try
            {
                doc = JsonDocument.Parse(json);
            }
            catch (Exception ex)
            {
                return "❌ JSON Parse Error: " + ex.Message + "\nAI Output:\n" + aiText;
            }

            var root = doc.RootElement;
            string action = root.GetProperty("action").GetString();

            using var db = new HrmanagementDbContext();

            switch (action)
            {
                case "delete":
                    return DeleteEmployee(db, root.GetProperty("id").GetString());

                case "update":
                    return UpdateEmployee(
                        db,
                        root.GetProperty("id").GetString(),
                        root.GetProperty("field").GetString(),
                        root.GetProperty("value").GetString()
                    );

                case "add":
                    return AddEmployee(db, root.GetProperty("data").GetRawText());

                default:
                    return "❗ Không hiểu yêu cầu.";
            }
        }

        // -------------------------
        //  TÁCH JSON TỪ AI
        // -------------------------
        private string ExtractJson(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            text = text.Trim();

            // Raw JSON
            if (text.StartsWith("{") && text.EndsWith("}"))
                return text;

            // JSON trong ```json ... ```
            int start = text.IndexOf('{');
            int end = text.LastIndexOf('}');

            if (start >= 0 && end > start)
            {
                string json = text.Substring(start, end - start + 1);

                try
                {
                    JsonDocument.Parse(json); // thử parse để chắc chắn
                    return json;
                }
                catch
                {
                    return null;
                }
            }

            return null;
        }

        // -------------------------
        // DELETE
        // -------------------------
        private string DeleteEmployee(HrmanagementDbContext db, string id)
        {
            var emp = db.Employees.FirstOrDefault(x => x.EmployeeId == id);
            if (emp == null)
                return $"❌ Không tìm thấy nhân viên {id}.";

            db.Employees.Remove(emp);
            db.SaveChanges();

            return $"✅ Đã xóa nhân viên {id}.";
        }

        // -------------------------
        // UPDATE
        // -------------------------
        private string UpdateEmployee(HrmanagementDbContext db, string id, string field, string value)
        {
            var emp = db.Employees.FirstOrDefault(x => x.EmployeeId == id);
            if (emp == null)
                return $"❌ Không tìm thấy nhân viên {id}.";

            var prop = typeof(Employee).GetProperty(field);
            if (prop == null)
                return $"❌ Không tồn tại thuộc tính '{field}'.";

            try
            {
                object converted = Convert.ChangeType(value, prop.PropertyType);
                prop.SetValue(emp, converted);
            }
            catch
            {
                return $"❌ Giá trị '{value}' không đúng kiểu của {field}.";
            }

            db.SaveChanges();
            return $"✅ Đã sửa {field} của {id} thành '{value}'.";
        }

        // -------------------------
        // ADD
        // -------------------------
        private string AddEmployee(HrmanagementDbContext db, string jsonData)
        {
            try
            {
                // Kiểm tra JSON có chứa data hay không
                if (string.IsNullOrWhiteSpace(jsonData))
                    return "❌ JSON data rỗng.";

                // Deserialize nhưng không crash
                var emp = JsonSerializer.Deserialize<Employee>(jsonData);

                if (emp == null)
                    return "❌ Không thể đọc dữ liệu nhân viên.";

                // Nếu EmployeeId bị thiếu → tự sinh ID
                if (string.IsNullOrWhiteSpace(emp.EmployeeId))
                {
                    emp.EmployeeId = GenerateEmployeeId(db);
                }

                // Kiểm tra PK đã tồn tại chưa
                if (db.Employees.Any(e => e.EmployeeId == emp.EmployeeId))
                    return $"❌ Mã nhân viên {emp.EmployeeId} đã tồn tại.";

                // Lưu DB
                db.Employees.Add(emp);
                db.SaveChanges();

                return $"✅ Đã thêm nhân viên mới: {emp.EmployeeId}.";
            }
            catch (Exception ex)
            {
                return "DEBUG JSON: " + jsonData;

            }
        }

        private string GenerateEmployeeId(HrmanagementDbContext db)
        {
            // Lấy EmployeeId lớn nhất (theo dạng chuỗi E001, E002...)
            var last = db.Employees
                .OrderByDescending(e => e.EmployeeId)
                .Select(e => e.EmployeeId)
                .FirstOrDefault();

            if (string.IsNullOrEmpty(last))
                return "E001"; // DB rỗng

            // Cắt bỏ chữ 'E' → lấy số
            if (int.TryParse(last.Substring(1), out int number))
            {
                int next = number + 1;
                return "E" + next.ToString("D3");
            }

            // Nếu parse lỗi (hiếm)
            return "E001";
        }


    }
}
