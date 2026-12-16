
using System;
using Contensive.Addons.DevTools.Controllers;
using Contensive.BaseClasses;

namespace Contensive.Addons.DevTools.Views {
    /// <summary>
    /// Manual Query addon - execute SQL queries against the database and view results.
    /// Developer-only access.
    /// </summary>
    public class ManualQueryClass : AddonBaseClass {
        //
        public override object Execute(CPBaseClass cp) {
            try {
                //
                // -- developer-only access
                if (!cp.User.IsDeveloper) {
                    return "<p>Access denied. Developer login required.</p>";
                }
                //
                // -- get the user's SQL archive file path
                string sqlFilename = cp.User.GetText("SQLArchive");
                if (string.IsNullOrEmpty(sqlFilename)) {
                    sqlFilename = $"sqlToolArchive\\SQLArchive{cp.User.Id:D9}.txt";
                    cp.User.SetProperty("SQLArchive", sqlFilename);
                }
                string sqlArchive = cp.CdnFiles.Read(sqlFilename);
                //
                // -- read form inputs
                int timeout = cp.Doc.GetInteger("Timeout");
                if (timeout == 0) { timeout = 30; }
                int pageSize = cp.Doc.GetInteger("PageSize");
                if (pageSize == 0) { pageSize = 10; }
                int pageNumber = cp.Doc.GetInteger("PageNumber");
                if (pageNumber == 0) { pageNumber = 1; }
                string sql = cp.Doc.GetText("SQL");
                if (string.IsNullOrEmpty(sql)) {
                    sql = cp.Doc.GetText("SQLList");
                }
                string button = cp.Doc.GetText("button");
                //
                // -- build results if Run button was clicked
                string resultsHtml = "";
                if (button == "Run" && !string.IsNullOrEmpty(sql)) {
                    resultsHtml = ManualQueryController.ExecuteAndRender(cp, sql, pageSize, pageNumber, sqlFilename, ref sqlArchive);
                }
                //
                // -- build form HTML
                string formBody = ManualQueryController.BuildFormHtml(sql, sqlArchive, pageSize, pageNumber, timeout);
                //
                // -- wrap in layout builder
                var layoutBuilder = cp.AdminUI.CreateLayoutBuilder();
                layoutBuilder.body = resultsHtml + formBody;
                layoutBuilder.title = "Run Manual Query";
                layoutBuilder.description = "This tool runs an SQL statement on the default datasource. If there is a result set, the set is printed in a table.";
                layoutBuilder.isOuterContainer = true;
                layoutBuilder.addFormButton("Cancel");
                layoutBuilder.addFormButton("Run");
                return layoutBuilder.getHtml();
            } catch (Exception ex) {
                cp.Site.ErrorReport(ex);
                return "<!-- Manual Query, Unexpected Exception -->";
            }
        }
    }
}
