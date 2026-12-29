// Entrega al instalador de Android el APK que descargo el actualizador (AppUpdater), y nada mas.
// No se exporta: solo puede leerlo el instalador, con el permiso temporal que se le da al abrirlo.
using System.IO;
using Android.Content;
using Android.Database;
using Android.OS;
using DemonDefencePC;

namespace DemonDefence
{
    [ContentProvider(new[] { AppUpdater.ProviderAuthority }, Exported = false, GrantUriPermissions = true)]
    public class UpdateProvider : ContentProvider
    {
        private static string Package(Android.Net.Uri uri)
        {
            string apk = AppUpdater.VerifiedPackage;
            return apk != null && uri.LastPathSegment == Path.GetFileName(apk) ? apk : null;
        }

        public override bool OnCreate() => true;

        public override string GetType(Android.Net.Uri uri) => "application/vnd.android.package-archive";

        public override ParcelFileDescriptor OpenFile(Android.Net.Uri uri, string mode)
        {
            string apk = Package(uri);
            if (apk == null || mode != "r") throw new Java.IO.FileNotFoundException(uri.ToString());
            return ParcelFileDescriptor.Open(new Java.IO.File(apk), ParcelFileMode.ReadOnly);
        }

        public override ICursor Query(Android.Net.Uri uri, string[] projection, string selection, string[] selectionArgs, string sortOrder)
        {
            string apk = Package(uri);
            string[] columns = projection ?? new[] { "_display_name", "_size" };
            var cursor = new MatrixCursor(columns);
            if (apk == null) return cursor;
            var row = new Java.Lang.Object[columns.Length];
            for (int i = 0; i < columns.Length; i++)
                row[i] = columns[i] == "_display_name" ? new Java.Lang.String(Path.GetFileName(apk))
                    : columns[i] == "_size" ? Java.Lang.Long.ValueOf(new FileInfo(apk).Length) : null;
            cursor.AddRow(row);
            return cursor;
        }

        public override Android.Net.Uri Insert(Android.Net.Uri uri, ContentValues values) => null;
        public override int Delete(Android.Net.Uri uri, string selection, string[] selectionArgs) => 0;
        public override int Update(Android.Net.Uri uri, ContentValues values, string selection, string[] selectionArgs) => 0;
    }
}
