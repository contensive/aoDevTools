
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Text;
using Contensive.BaseClasses;

namespace Contensive.Addons.DevTools.Controllers {
    /// <summary>
    /// Business logic for the Manual Query addon.
    /// Handles SQL execution, result rendering, and SQL history management.
    /// </summary>
    public static class ManualQueryController {
        //
        // ====================================================================================================
        /// <summary>
        /// Execute the SQL query, render results as HTML, and update the SQL archive.
        /// </summary>
        public static string ExecuteAndRender(CPBaseClass cp, string sql, int pageSize, int pageNumber, string sqlFilename, ref string sqlArchive) {
            var stream = new StringBuilder();
            //
            // -- update the SQL archive (keep last 10 unique queries)
            if (!string.IsNullOrEmpty(sql)) {
                string sqlOneLine = sql.Replace(Environment.NewLine, " ").Replace("\n", " ").Replace("\r", " ");
                string archiveOld = (sqlArchive ?? "").Replace(sqlOneLine + Environment.NewLine, "");
                var newArchive = new StringBuilder();
                newArchive.AppendLine(sqlOneLine);
                int lineCount = 0;
                if (!string.IsNullOrEmpty(archiveOld)) {
                    string[] oldLines = archiveOld.Split(new[] { Environment.NewLine, "\n" }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string line in oldLines) {
                        if (lineCount >= 9) { break; }
                        string trimmed = line.Trim();
                        if (!string.IsNullOrWhiteSpace(trimmed)) {
                            newArchive.AppendLine(trimmed);
                            lineCount++;
                        }
                    }
                }
                sqlArchive = newArchive.ToString();
                cp.CdnFiles.Save(sqlFilename, sqlArchive);
            }
            //
            // -- execute the query
            stream.Append($"<p>{DateTime.Now} Executing sql [{WebUtility.HtmlEncode(sql)}]");
            DataTable dt = null;
            try {
                int startRecord = pageSize * (pageNumber - 1);
                dt = cp.Db.ExecuteQuery(sql, startRecord, pageSize);
            } catch (Exception ex) {
                stream.Append($"<br>{DateTime.Now} SQL execution returned an error: {WebUtility.HtmlEncode(ex.Message)}");
                stream.Append($"<p>{DateTime.Now} Done</p>");
                return stream.ToString();
            }
            //
            // -- check results
            if (dt == null || dt.Rows == null) {
                stream.Append($"<br>{DateTime.Now} SQL returned invalid data.");
                stream.Append($"<p>{DateTime.Now} Done</p>");
                return stream.ToString();
            }
            stream.Append($"<br>{DateTime.Now} SQL executed successfully");
            if (dt.Rows.Count == 0) {
                stream.Append($"<br>{DateTime.Now} The SQL returned no data.");
                stream.Append($"<p>{DateTime.Now} Done</p>");
                return stream.ToString();
            }
            //
            // -- render results table
            stream.Append($"<br>{DateTime.Now} The following results were returned");
            stream.Append("<br></p>");
            stream.Append("<table class=\"table table-bordered table-hover table-sm table-striped\">");
            stream.Append("<thead class=\"thead-inverse\"><tr>");
            foreach (DataColumn dc in dt.Columns) {
                stream.Append($"<th>{WebUtility.HtmlEncode(dc.ColumnName)}</th>");
            }
            stream.Append("</tr></thead>");
            foreach (DataRow row in dt.Rows) {
                stream.Append("<tr>");
                foreach (DataColumn dc in dt.Columns) {
                    object cellValue = row[dc];
                    if (cellValue == null || cellValue == DBNull.Value) {
                        stream.Append("<td>[null]</td>");
                    } else {
                        string cellText = cellValue.ToString();
                        if (string.IsNullOrEmpty(cellText)) {
                            stream.Append("<td>[empty]</td>");
                        } else {
                            stream.Append($"<td>{WebUtility.HtmlEncode(cellText)}</td>");
                        }
                    }
                }
                stream.Append("</tr>");
            }
            stream.Append("</table>");
            stream.Append($"<p>{DateTime.Now} Done</p>");
            return stream.ToString();
        }
        //
        // ====================================================================================================
        /// <summary>
        /// Build the form HTML for the Manual Query tool (SQL input, history dropdown, pagination controls).
        /// </summary>
        public static string BuildFormHtml(string sql, string sqlArchive, int pageSize, int pageNumber, int timeout) {
            var stream = new StringBuilder();
            //
            // -- SQL textarea
            stream.Append("<div class=\"form-group\" style=\"margin:10px 0;\">");
            stream.Append("<label for=\"SQL\"><strong>SQL Statement</strong></label>");
            stream.Append($"<textarea name=\"SQL\" id=\"SQL\" class=\"form-control\" rows=\"5\" style=\"font-family:monospace;\">{WebUtility.HtmlEncode(sql ?? "")}</textarea>");
            stream.Append("</div>");
            //
            // -- previous queries dropdown
            if (!string.IsNullOrWhiteSpace(sqlArchive)) {
                string[] archiveLines = sqlArchive.Split(new[] { Environment.NewLine, "\n" }, StringSplitOptions.RemoveEmptyEntries);
                if (archiveLines.Length > 0) {
                    stream.Append("<div class=\"form-group\" style=\"margin:10px 0;\">");
                    stream.Append("<label for=\"SQLList\"><strong>Previous Queries</strong></label>");
                    stream.Append("<select name=\"SQLList\" id=\"SQLList\" class=\"form-control\" onchange=\"document.getElementById('SQL').value=this.options[this.selectedIndex].text;\">");
                    stream.Append("<option value=\"\">-- select a previous query --</option>");
                    int index = 0;
                    foreach (string line in archiveLines) {
                        string trimmed = line.Trim();
                        if (!string.IsNullOrWhiteSpace(trimmed)) {
                            stream.Append($"<option value=\"{index}\">{WebUtility.HtmlEncode(trimmed)}</option>");
                            index++;
                        }
                    }
                    stream.Append("</select>");
                    stream.Append("</div>");
                }
            }
            //
            // -- page size, page number, timeout in a row
            stream.Append("<div class=\"form-row\" style=\"margin:10px 0;\">");
            stream.Append("<div class=\"form-group\" style=\"display:inline-block;margin-right:20px;\">");
            stream.Append("<label for=\"PageSize\"><strong>Page Size</strong></label>&nbsp;");
            stream.Append($"<input type=\"text\" name=\"PageSize\" id=\"PageSize\" value=\"{pageSize}\" size=\"5\" class=\"form-control\" style=\"display:inline-block;width:auto;\">");
            stream.Append("</div>");
            stream.Append("<div class=\"form-group\" style=\"display:inline-block;margin-right:20px;\">");
            stream.Append("<label for=\"PageNumber\"><strong>Page Number</strong></label>&nbsp;");
            stream.Append($"<input type=\"text\" name=\"PageNumber\" id=\"PageNumber\" value=\"{pageNumber}\" size=\"5\" class=\"form-control\" style=\"display:inline-block;width:auto;\">");
            stream.Append("</div>");
            stream.Append("<div class=\"form-group\" style=\"display:inline-block;margin-right:20px;\">");
            stream.Append("<label for=\"Timeout\"><strong>Timeout (sec)</strong></label>&nbsp;");
            stream.Append($"<input type=\"text\" name=\"Timeout\" id=\"Timeout\" value=\"{timeout}\" size=\"5\" class=\"form-control\" style=\"display:inline-block;width:auto;\">");
            stream.Append("</div>");
            stream.Append("</div>");
            return stream.ToString();
        }
    }
}
