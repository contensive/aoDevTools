
namespace Contensive.Addons.DevTools {
    public static class Constants {
        //
        // -- collection
        public const string guidCollection = "{F4639831-ACAA-4B19-A6EF-B6E843A0C36B}";
        //
        // -- addon GUIDs
        public const string guidFileManagerAddon = "{5032C946-5296-4C46-92E6-66F1F7D1EA53}";
        public const string guidManualQueryAddon = "{645F0739-D89F-463D-958B-33E3D8C68D58}";
        public const string guidAutoUninstallAddon = "{CBBB91A8-D20A-411E-8081-9ABD9899DB74}";
        //
        // -- auto-uninstall configuration
        public const double ExpirationHours = 4.0;
        //
        // -- errors for resultErrList
        public enum ResultErrorEnum {
            errPermission = 50,
            errDuplicate = 100,
            errVerification = 110,
            errRestriction = 120,
            errInput = 200,
            errAuthentication = 300,
            errAdd = 400,
            errSave = 500,
            errDelete = 600,
            errLookup = 700,
            errLoad = 710,
            errContent = 800,
            errMiscellaneous = 900
        }
        //
        // -- http errors
        public enum HttpErrorEnum {
            badRequest = 400,
            unauthorized = 401,
            forbidden = 403,
            notFound = 404,
            internalServerError = 500
        }
    }
}
