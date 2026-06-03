using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Lab2.Models;

namespace Lab2.Helpers
{
    // Внешний вспомогательный метод (Часть III)
    public static class StudentHelpers
    {
        public static MvcHtmlString StudentTable(
            this HtmlHelper html,
            List<StudentModel> students,
            string title)
        {
            if (students == null || students.Count == 0)
                return MvcHtmlString.Create("<p>Список пуст.</p>");

            var sb = new StringBuilder();

            sb.AppendFormat("<h3>{0} (внешний метод)</h3>", title);
            sb.Append("<table border=\"1\" cellpadding=\"5\">");
            sb.Append("<tr>");
            sb.Append("<th>№</th>");
            sb.Append("<th>Номер зачётной книжки</th>");
            sb.Append("<th>Фамилия</th>");
            sb.Append("<th>Имя</th>");
            sb.Append("<th>Группа</th>");
            sb.Append("<th>Дата поступления</th>");
            sb.Append("<th>Примечание</th>");
            sb.Append("</tr>");

            for (int i = 0; i < students.Count; i++)
            {
                var s = students[i];
                sb.Append("<tr>");
                sb.AppendFormat("<td>{0}</td>", i + 1);
                sb.AppendFormat("<td>{0}</td>", s.StudentId);
                sb.AppendFormat("<td>{0}</td>", s.LastName);
                sb.AppendFormat("<td>{0}</td>", s.FirstName);
                sb.AppendFormat("<td>{0}</td>", s.GroupName);
                sb.AppendFormat("<td>{0:dd.MM.yyyy}</td>", s.EnrollmentDate);
                sb.AppendFormat("<td>{0}</td>", s.Note);
                sb.Append("</tr>");
            }

            sb.Append("</table>");
            return MvcHtmlString.Create(sb.ToString());
        }
    }
}
