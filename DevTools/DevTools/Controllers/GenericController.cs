
using System;
using System.Linq;

namespace Contensive.Addons.DevTools {
    namespace Controllers {
        public static class GenericController {
            //
            //====================================================================================================
            /// <summary>
            /// true if argument is numeric
            /// </summary>
            public static bool isNumeric(string value) {
                return value.All(char.IsNumber);
            }
            //
            //====================================================================================================
            /// <summary>
            /// return true if the date is empty or null.
            /// </summary>
            public static bool isDateEmpty(DateTime srcDate) {
                return (srcDate < new DateTime(1900, 1, 1));
            }
            //
            //====================================================================================================
            /// <summary>
            /// if date is invalid, set to minValue
            /// </summary>
            public static DateTime encodeMinDate(DateTime srcDate) {
                if (isDateEmpty(srcDate)) { return DateTime.MinValue; }
                return srcDate;
            }
            //
            //====================================================================================================
            /// <summary>
            /// if valid date, return the short date, else return blank string
            /// </summary>
            public static string getShortDateString(DateTime srcDate) {
                if (!isDateEmpty(srcDate)) { return encodeMinDate(srcDate).ToShortDateString(); }
                return string.Empty;
            }
            //
            //====================================================================================================
            /// <summary>
            /// create a string for sort order -- convert integer to normalized string (7 digit numeric string)
            /// </summary>
            public static string getSortOrderFromInteger(int id) {
                return id.ToString().PadLeft(7, '0');
            }
            //
            //====================================================================================================
            /// <summary>
            /// create a string for html input requirement (yyyy-mm-dd format)
            /// </summary>
            public static string getDateForHtmlInput(DateTime source) {
                if (isDateEmpty(source)) {
                    return "";
                } else {
                    return source.Year + "-" + source.Month.ToString().PadLeft(2, '0') + "-" + source.Day.ToString().PadLeft(2, '0');
                }
            }
            //
            // ====================================================================================================
            /// <summary>
            /// buffer an url to include protocol
            /// </summary>
            public static string verifyProtocol(string url) {
                //
                // -- allow empty
                if ((string.IsNullOrWhiteSpace(url))) {
                    return string.Empty;
                }
                //
                // -- allow /myPage
                if ((url.Substring(0, 1) == "/")) {
                    return url;
                }
                //
                // -- allow if it includes ://
                if ((!url.IndexOf("://").Equals(-1))) {
                    return url;
                }
                //
                // -- add http://
                return "http://" + url;
            }
        }
    }
}
